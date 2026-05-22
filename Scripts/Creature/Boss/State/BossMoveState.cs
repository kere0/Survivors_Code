using UnityEngine;

public class BossMoveState : BaseBossState
{
    public BossMoveState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.animator.CrossFade(BLEND_MOVE, 0.1f);
    }
    public override void Update()
    {
        boss.Move();
        // 스킬 쿨 안 돌았으면 플레이어 따라다님
        switch (boss.currentPhase)
        {
            case 1:
                Phase1Pattern();
                break;
            case 2:
                Phase2Pattern();
                break;
        }
    }
    private void Phase1Pattern()
    {
        bool canUseSpear = boss.spearCooldown <= 0 && boss.skillIntervalCooldown <= 0;
        bool laserDistanceCheck = Vector3.Distance(boss.player.transform.position, boss.transform.position) >= 5f;
        bool canUseLaser = boss.laserCooldown <= 0 && boss.skillIntervalCooldown <= 0 && laserDistanceCheck;
        // 2. 둘 다 사용 가능할 때 (랜덤 선택)
        if (canUseSpear && canUseLaser)
        {
            if (Random.Range(0, 2) == 0)
                stateMachine.ChangeState(boss.P1SpearSkillState);
            else
                stateMachine.ChangeState(boss.P1LaserSkillState);
            return;
        }
        // 3. 하나만 사용 가능할 때
        // [패턴 3: 스피어 - 11초 쿨]
        if (canUseSpear == true)
        {
            stateMachine.ChangeState(boss.P1SpearSkillState);
            return;
        }
        // [패턴 2: 레이저 - 5초 쿨]
        if (canUseLaser == true)
        {
            stateMachine.ChangeState(boss.P1LaserSkillState);
            return;
        }
        // [패턴 1: 평타 - 3초 쿨 & 거리 체크]
        float distSqr = (boss.player.transform.position - boss.transform.position).sqrMagnitude;
        
        if (distSqr < boss.attackRange * boss.attackRange && boss.normalAttackCooldown <= 0)
        {
            stateMachine.ChangeState(boss.AttackState);
        }
    }
    private void Phase2Pattern()
    {
        bool canUseSpear = boss.puddleCooldown <= 0 && boss.skillIntervalCooldown <= 0;
        bool canUseLaser = boss.fireballCooldown <= 0 && boss.skillIntervalCooldown <= 0;
        // 2. 둘 다 사용 가능할 때 (랜덤 선택)
        if (canUseSpear && canUseLaser)
        {
            if (Random.Range(0, 2) == 0)
                stateMachine.ChangeState(boss.P2BloodPuddleSkillState);
            else
                stateMachine.ChangeState(boss.P2FireballBarrageState);
            return;
        }
        // 3. 하나만 사용 가능할 때
        // [패턴 3: 웅덩이 - 11초 쿨]
        if (canUseSpear == true)
        {
            stateMachine.ChangeState(boss.P2BloodPuddleSkillState);
            return;
        }
        // [패턴 2: 파이어볼 - 5초 쿨]
        if (canUseLaser == true)
        {
            stateMachine.ChangeState(boss.P2FireballBarrageState);
            return;
        }
        // [패턴 1: 평타 - 3초 쿨 & 거리 체크]
        float distSqr = (boss.player.transform.position - boss.transform.position).sqrMagnitude;
        
        if (distSqr < boss.attackRange * boss.attackRange && boss.normalAttackCooldown <= 0)
        {
            stateMachine.ChangeState(boss.AttackState);
        }
    }
    public override void Exit()
    {
        
    }
}
