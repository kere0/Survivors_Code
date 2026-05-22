using System.Collections;
using UnityEngine;

public class BossAttackState :  BaseBossState
{
    private bool shouldDamage = false;
    private bool isAttacking = false;
    private static readonly int ATTACK = Animator.StringToHash("Attack");

    public BossAttackState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.StartCoroutine(attack());
    }

    public override void Update()
    {
        if (isAttacking == true)
        {
            CheckSectorAttack();
        }
    }
    public override void Exit() { }
    private IEnumerator attack()
    {
        boss.animator.CrossFade(ATTACK, 0.1f, 0, 0f);
        yield return null;
        // 섞고 있는 중인지 확인
        while (boss.animator.IsInTransition(0)) 
        {
            yield return null;
        }
        while (boss.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.99f)
        {
            yield return null; 
        }
        boss.normalAttackCooldown = boss.normalAttackMax;
        boss.StateMachine.ChangeState(boss.MoveState);
    }
    private void CheckSectorAttack()
    {
        if (shouldDamage == true) return;
        Vector3 dirToPlayer = (boss.player.transform.position - boss.transform.position).normalized;
        
        // 내적 계산
        float dot = Vector3.Dot(boss.transform.forward, dirToPlayer);
        float distSqr = (boss.player.transform.position - boss.transform.position).sqrMagnitude;
        float rangSqr = boss.attackRange + 5f * boss.attackRange + 5f;

        if (distSqr <= rangSqr && dot >= 0.7f)
        {
            CombatEvent combatEvent = new CombatEvent();
            combatEvent.Receiver = boss.player.GetComponent<IDamageable>();
            combatEvent.Damage = 10;
            CombatSystem.Instance.AddCombatEvent(combatEvent);
            boss.player.ApplyKnockback((boss.player.transform.position - boss.transform.position).normalized, 5f, 1);

            shouldDamage = true;
        }
    }
    public override void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "OnIndicator":
                OnIndicator();
                break;
            case "OnHitStart":
               isAttacking = true;
                break;
            case "OnHitEnd":
                isAttacking = false;
                shouldDamage = false;
                boss.attackIndicator.gameObject.SetActive(false);
                break;
        }
    }
    private void OnIndicator()
    {
        boss.attackIndicator.gameObject.SetActive(true);
        boss.attackIndicator.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        boss.attackIndicator.Play(true);
    }
}
