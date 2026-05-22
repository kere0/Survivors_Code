using System;
using System.Collections;
using TopsonGames.MeshAnimationSystem;
using UnityEngine;
using UnityEngine.Serialization;

public enum State
{
    None,
    Move,
    Attack,
    Knockback,
    Dash,
    Dead
}

public enum AnimatorType
{
    Animator,
    MeshAnimator
}
public static class AnimHash
{
    public static readonly int IDLE = Animator.StringToHash("Idle");
    public static readonly int MOVE = Animator.StringToHash("Move");
}
public abstract class BaseMonster : BaseCreature
{
    private static int globalSpawnIdCounter = 0;
    public int spawnId { get; private set; }
    public PlayerController player;
    public Vector2Int currentCell = new Vector2Int(Int32.MinValue, Int32.MinValue);
    protected float damage;
    public float radius;
    private float rvoRange = 5f;
    public State state =  State.Move;
    public AnimatorType animatorType = AnimatorType.Animator;
    public float attackRange = 0;
    public float stoppingDistance = 1f;
    public float timer = 9999;
    public float attackInterval = 2f;
    public bool isAttacking = false;
    
    public float bodyAttackCooldown = 0f;
    public float bodyAttackCooldownMax => 1f;
    
    public MeshAnimator meshAnimator;
    protected static readonly int ATTACK = Animator.StringToHash("Attack");
    protected static readonly int BLENDMOVE = Animator.StringToHash("BlendMove");
    
    // Hit
    public SkinnedMeshRenderer skinnedMeshRenderer;
    public Material originalMaterial;
    public Material hitMaterial;
    public Coroutine resetCoroutine;
    private void OnEnable()
    {
        isDead = false;
        currentHp = maxHp;
    }
    protected virtual void Start()
    {
        state =  State.Move;
        isDead = false;
    }
    private void Update()
    {
        Tick();
        if (bodyAttackCooldown > 0 ) bodyAttackCooldown -= Time.deltaTime;
        BodyCollisionCheck();
    }

    protected abstract void Tick();
    public virtual void OnHit()
    {
        skinnedMeshRenderer.sharedMaterial = hitMaterial;
        if (resetCoroutine != null)
        {
            StopCoroutine(resetCoroutine);
        }
        resetCoroutine = StartCoroutine(ResetColorRoutine());
    }
    public virtual IEnumerator ResetColorRoutine()
    {
        yield return new WaitForSeconds(0.1f); 
        skinnedMeshRenderer.sharedMaterial = originalMaterial; 
    }

    public virtual void AnimPlay(int animHashName)
    {
        meshAnimator.Play(animHashName);
    }
    private void BodyCollisionCheck()
    {
        if (bodyAttackCooldown <= 0)
        {
            float sqrMagnitude = Vector3.SqrMagnitude(player.transform.position - transform.position);
            if (sqrMagnitude < radius * radius)
            {
                CombatEvent combatEvent = new CombatEvent();
                combatEvent.Receiver = player.GetComponent<IDamageable>();
                combatEvent.Damage = 10;
                CombatSystem.Instance.AddCombatEvent(combatEvent);
                bodyAttackCooldown = bodyAttackCooldownMax;
            }
        }
    }
    public void SetData(MonsterData data)
    {
        creatureType = data.CreatureType;
        maxHp = data.MaxHp;
        damage = data.Damage;
        speed = data.Speed;
        radius = data.Radius;
        stoppingDistance = data.StoppingDistance;
        attackRange = data.AttackRange;
        attackInterval = data.AttackInterval;
        currentHp = maxHp;
        spawnId = ++globalSpawnIdCounter; 
        if (globalSpawnIdCounter >= int.MaxValue) globalSpawnIdCounter = 0;
    }
    public void Move()
    {
        if (slowTimer > 0)
        {
            slowTimer -= Time.deltaTime;  
        }
        else
        {
            currentSlowMultiplier = 1f;
        }
        Vector3 dir = player.transform.position - transform.position;
        Vector3 moveDir = Vector3.zero;
        Vector3 rvoForceDir = CalculateAvoidanceForce();
        float sqrDistance = Vector3.SqrMagnitude(dir);
        //moveDir = dir.normalized;
        if (sqrDistance > stoppingDistance * stoppingDistance)
        {
            moveDir = dir.normalized;
        }
        else
        {
            // 사거리 안일 때: separationDir가 플레이어 쪽(안쪽)으로 작용하지 못하게 막음
            // 플레이어 방향(playerDir)과 separationDir의 내적을 확인하여 
            // 안쪽으로 밀리는 성분이 있다면 그 부분만 제거
            // 기준 A가 서 B에 투영해서 해당 힘을 구한후에 플레이어 쪽으로 주는 힘에서 해당 힘의 비율만큼 곱한뒤 빼줌
            float dot = Vector3.Dot(rvoForceDir, dir.normalized);
            if (dot > 0) 
            {
                // 플레이어 방향으로 밀리는 힘을 제거
                rvoForceDir -= dir.normalized * dot;
            }
        }
        animator.SetFloat(AnimHash.MOVE, moveDir.magnitude, 0.05f, Time.deltaTime);
        transform.position += (moveDir + rvoForceDir * 1.5f) * (speed * currentSlowMultiplier * Time.deltaTime);
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            moveDir.y = 0;
            Quaternion lookRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, 360f * Time.deltaTime);
        }
    }
    public void Rotate()
    {
        Vector3 dir = (player.transform.position - transform.position).normalized;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, 360f * Time.deltaTime);
        }
    }
    private Vector3 CalculateAvoidanceForce() 
    {
        Vector3 avoidanceForce = Vector3.zero;
    
        foreach (BaseMonster neighbor in GridManager.Instance.GetNeighborMonsters(transform.position, rvoRange))
        {
            if (neighbor == this) continue;
            
            Vector3 pushDir = transform.position - neighbor.transform.position;
            pushDir.y = 0;
            float sqrDist = pushDir.sqrMagnitude;
            float minDist = radius + neighbor.radius;
            if (sqrDist < minDist * minDist && sqrDist > 0.0001f)
            {
                float dist = Mathf.Sqrt(sqrDist);
                // 백터에서 길이 빼서 최적화
                avoidanceForce += (pushDir / dist) * (minDist - dist);
            }
        }
        return avoidanceForce;
    }
    public override void ApplyKnockback(Vector3 knockDir, float knockPower, float duration)
    {
        base.ApplyKnockback(knockDir, knockPower, duration);
        state = State.Knockback;
    }
    protected void UpdateKnockBack()
    {
        elapsed += Time.deltaTime;
        float t = 1f - (elapsed / knockTime); // 점점 줄어드는 힘
        transform.position += knockDir * (knockPower * t * Time.deltaTime);

        if (elapsed >= knockTime)
        {
            state = State.Move;
        }
    }
    protected override void Die( )
    {
        if (isDead) return;
        isDead = true;
        GameObject go = Managers.Resource.Instantiate("DeadEffect", pooling: true);
        go.transform.position = hitPos.position;
        GridManager.Instance.DeleteGrid(this);
        BattleManager.Instance.OnMonsterDead.Invoke(this);
        currentHp = 0;
        if (resetCoroutine != null)
        {
            StopCoroutine(resetCoroutine);
            skinnedMeshRenderer.sharedMaterial = originalMaterial; 
        }
        Managers.Pool.ObjPush(gameObject);
    }
    private void OnDisable()
    {
        currentCell = new Vector2Int(Int32.MinValue, Int32.MinValue);
    }
}
