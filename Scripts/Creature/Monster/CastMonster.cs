using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;

public class CastMonster : BaseMonster
{
    private float fireBallMaxDistance = 13f;
    [SerializeField] private Transform castPos;
    private Vector3 targetPos;
    
    protected override void Tick()
    {
        switch (state)
        {
            case State.Move:
                MoveState();
                break;
            case State.Attack:
                AttackState();
                break;
            case State.Knockback:
                UpdateKnockBack();
                break;
        }
    }
    private void MoveState()
    {
        float distSqr = (player.transform.position - transform.position).sqrMagnitude;
        Move();
        Rotate();
        timer += Time.deltaTime;
        if (distSqr < attackRange * attackRange)
        {
            if (timer >= attackInterval)
            {
                state = State.Attack;
            }
        }
    }
    private void AttackState()
    {
        if (isAttacking == true) return;
        //timer += Time.deltaTime;
        Rotate();
        if (timer >= attackInterval)
        {
            isAttacking = true;
            targetPos = player.transform.position;
            animator.Play(ATTACK);
        }
    }
    private void Fire()
    {
        if (state != State.Attack) return;
        FireBall fireBall = Managers.Resource.Instantiate("FireBall", pooling: true).GetComponent<FireBall>();
        fireBall.transform.position = castPos.position;
        Vector3 aimDir = (targetPos - castPos.position).normalized;
        aimDir.y = 0;
        fireBall.transform.rotation = Quaternion.LookRotation(aimDir);
        fireBall.InitFireBall(aimDir, fireBallMaxDistance, damage, 7f);
        
    }
    private void EndFire()
    {
        isAttacking = false;
        timer = 0;
        state = State.Move;
        animator.CrossFade(BLENDMOVE, 0.1f);
        animator.SetFloat(AnimHash.MOVE, 0);

        // animator.SetFloat("Move", 0, 0.05f, Time.deltaTime);
        // animator.Play("BlendMove");
    }
    public override void ApplyKnockback(Vector3 knockDir, float knockPower, float duration)
    {
        EndFire();
        base.ApplyKnockback(knockDir, knockPower, duration);
    }
    public override void TakeDamage(float damage)
    {
        if (isDead == true) return;
        if (currentHp > 0)
        {
            OnHit();
            currentHp -= damage;
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
        }
        if (currentHp <= 0)
        {
            Die();
        }
    }
}
