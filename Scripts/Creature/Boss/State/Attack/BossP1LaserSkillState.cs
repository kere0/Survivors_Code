using System.Collections;
using UnityEngine;

public class BossP1LaserSkillState : BaseBossState
{
    private int skillCount;
    private Vector3 targetPos;
    private Vector3 laserRotation;
    private bool isActiveIndicator = false;
    public BossP1LaserSkillState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        isActiveIndicator = false;
        boss.StartCoroutine(UseSkillCoroutine());
    }

    public override void Update()
    {
        if (isActiveIndicator == false)
        {
            boss.Rotate();
        }
    }
    public override void Exit() { }
    private IEnumerator UseSkillCoroutine()
    {
        int currentCount = 0;
        skillCount = Random.Range(2, 4);
        while (currentCount < skillCount)
        {
            currentCount++;
            boss.animator.CrossFade(SPELLB, 0.1f, 0, 0f);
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
        boss.laserCooldown = boss.laserMax;
        boss.skillIntervalCooldown = boss.skillIntervalColldownMax;
        boss.StateMachine.ChangeState(boss.MoveState);
    }
    public override void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "OnIndicator":
                GameObject indicator = Managers.Resource.Instantiate("Indicator_BossLaser", pooling: true);
                targetPos = (boss.player.transform.position - boss.laserMuzzle.transform.position).normalized;
                targetPos.y = 0;
                Vector3 finalPos = boss.laserMuzzle.transform.position;
                finalPos.y -= 1.3f;
                indicator.transform.position = finalPos;
                indicator.transform.rotation = Quaternion.LookRotation(targetPos);
                laserRotation = indicator.transform.eulerAngles;
                isActiveIndicator = true;
                break;
            case "OnLaser":
                BossP1Laser laser = Managers.Resource.Instantiate("BossPhase1Laser", pooling: true).GetComponent<BossP1Laser>();
                laser.transform.position = boss.laserMuzzle.transform.position;
                Vector3 finalRotation = new Vector3(90, laserRotation.y + 90f, 90);
                laser.transform.rotation = Quaternion.Euler(finalRotation);
                break;
            case "FireEnd":
                isActiveIndicator = false;
                break;
        }
    }
}
