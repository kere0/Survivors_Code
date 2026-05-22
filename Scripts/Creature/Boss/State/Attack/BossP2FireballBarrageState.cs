using System.Collections;
using UnityEngine;

public class BossP2FireballBarrageState : BaseBossState
{
    private int skillCount;
    private int fireballCount = 3;
    private float fireBallMaxDistance = 20f;
    private int damage = 10;
    private float spreadAngle = 50f;
    private Vector3 targetPos;
    private bool isAttacking = false;
    public BossP2FireballBarrageState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.StartCoroutine(UseSkillCoroutine());
    }

    public override void Update()
    {
        if (isAttacking == false)
        {
            boss.Rotate();
        }
    }

    public override void Exit() { }
    private IEnumerator UseSkillCoroutine()
    {
        int currentCount = 0;
        skillCount = Random.Range(3, 6);
        while (currentCount < skillCount)
        {
            currentCount++;
            boss.animator.CrossFade(SPELLB, 0.1f, 0, 0f);
            isAttacking = true;
            targetPos = boss.player.transform.position - boss.fireballMuzzle.transform.position;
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
        }
        boss.fireballCooldown = boss.fireballMax;
        boss.skillIntervalCooldown = boss.skillIntervalColldownMax;
        boss.StateMachine.ChangeState(boss.MoveState);
    }
    public override void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "Fire":
                Fire();
                break;
            case "FireEnd":
                isAttacking = false;
                break;
        }
    }
    public void Fire()
    {
        for (int i = 0; i < fireballCount; i++)
        {
            // 1. 총알마다 부여할 회전 각도 계산
            float angleStep = spreadAngle / (fireballCount - 1);
            float currentAngle = (angleStep * i) - (spreadAngle / 2f);

            // 2. aimDir를 Y축 기준으로 currentAngle만큼 회전시킨 방향 구하기
            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            Vector3 fireDir = rotation * targetPos.normalized;
            fireDir.y = 0;
            // 3. 생성 및 발사
            FireBall fireBall = Managers.Resource.Instantiate("BossFireBall", pooling: true).GetComponent<FireBall>();
            fireBall.transform.rotation = Quaternion.LookRotation(fireDir);
            fireBall.transform.position = boss.fireballMuzzle.transform.position;
            fireBall.InitFireBall(fireDir, fireBallMaxDistance, damage, 13);
        }
    }
}
