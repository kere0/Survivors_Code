using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.VFX;

public class BossMonster : BaseMonster
{
    public BossStateMachine StateMachine { get; private set; }
    // 상태
    public BossApearanceState ApearanceState { get; private set; }
    public BossP2ApearanceState P2ApearanceState { get; private set; }

    public BossMoveState MoveState { get; private set; }
    public BossAttackState AttackState { get; private set; }
    public BossP2FireballBarrageState P2FireballBarrageState { get; private set; }
    public BossP2BloodPuddleSkillState P2BloodPuddleSkillState { get; private set; }
    public BossP1LaserSkillState P1LaserSkillState { get; private set; }
    public BossP1SpearSkillState P1SpearSkillState { get; private set; }
    
    public BossVisual bossVisual;

    public Transform fireballMuzzle;
    public Transform laserMuzzle;
    
    public int currentPhase = 1;
    public bool isTransitioningPhase = false;
    public ParticleSystem bossGateEffect;
    public VisualEffect shieldEffect;
    
    public ParticleSystem attackIndicator;
    // 스킬 쿨타임 (현재 남은 시간)
    public float skillIntervalCooldown = 0f;

    public float normalAttackCooldown = 0f;

    // Phase1
    public float spearCooldown = 0f;
    public float laserCooldown = 0f;
    // Phase2
    public float puddleCooldown = 0f;
    public float fireballCooldown = 0f;
    
    
    // 설정값
    public float skillIntervalColldownMax => 3f;
    public float normalAttackMax => 1f;
    // Phase1
    public float spearMax => 11f;
    public float laserMax => 5f;
    // Phase2
    public float puddleMax => 11f; // 7초 뒤에 사라지게
    public float fireballMax => 5f;
    
    protected override void Awake()
    {
        TryGetComponent(out animator);
        StateMachine = new BossStateMachine(); 
        ApearanceState = new BossApearanceState(this, StateMachine);
        MoveState = new BossMoveState(this, StateMachine);
        AttackState = new BossAttackState(this, StateMachine);
        P2FireballBarrageState = new BossP2FireballBarrageState(this, StateMachine);
        P2BloodPuddleSkillState = new BossP2BloodPuddleSkillState(this, StateMachine);
        P1LaserSkillState = new BossP1LaserSkillState(this, StateMachine);
        P1SpearSkillState = new BossP1SpearSkillState(this, StateMachine);
        P2ApearanceState = new BossP2ApearanceState(this, StateMachine);
    }
    protected override void Start()
    {
        attackIndicator.gameObject.SetActive(false);
        state = State.None;
        StateMachine.Init(ApearanceState);
        isDead = false;
        currentPhase = 1;
    }

    protected override void Tick()
    {
        StateMachine.Update();
        // 매 프레임 쿨타임 감소
        if (skillIntervalCooldown > 0) skillIntervalCooldown -= Time.deltaTime;
        // Phase1
        if (puddleCooldown > 0) puddleCooldown -= Time.deltaTime;
        if (fireballCooldown > 0) fireballCooldown -= Time.deltaTime;
        if (normalAttackCooldown > 0) normalAttackCooldown -= Time.deltaTime;
        // Phase2
        if(spearCooldown > 0) spearCooldown -= Time.deltaTime;
        if(laserCooldown > 0) laserCooldown -= Time.deltaTime;
    }
    public override void OnHit()
    {
        bossVisual.Hit();
        if (resetCoroutine != null)
        {
            StopCoroutine(resetCoroutine);
        }
        resetCoroutine = StartCoroutine(ResetColorRoutine());
    }
    public override IEnumerator ResetColorRoutine()
    {
        yield return new WaitForSeconds(0.1f);
        if (currentPhase == 1)
        {
            bossVisual.ResetPhase1Mat();
        }
        else if (currentPhase == 2)
        {
            bossVisual.ResetPhase2Mat();
        }
    }
    public override void TakeDamage(float damage)
    {
        if (isDead == true) return;
        if (isTransitioningPhase == true) return; 
        if (currentHp > 0)
        {
            OnHit();
            currentHp -= damage;
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
            if (currentPhase == 1)
            {
                if (0.3f > currentHp / maxHp)
                {
                    StopAllCoroutines();
                    bossVisual.ResetPhase1Mat();
                    StateMachine.ChangeState(P2ApearanceState);
                }
            }
        }
        if (currentHp <= 0)
        {
            Die();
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
        gameObject.SetActive(false);
        currentHp = 0;
        BattleManager.Instance.battleTime = 7f;
        BattleManager.Instance.isBossDead = true;
    }
    public void OnAnimationEvent(string eventName)
    {
        StateMachine.CurrentState.HandleEvent(eventName);
    }
}
