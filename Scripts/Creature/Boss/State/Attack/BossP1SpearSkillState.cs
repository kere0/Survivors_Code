using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossP1SpearSkillState : BaseBossState
{
    private int skillCount;
    private Vector3 targetPos;
    public BossP1SpearSkillState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.StartCoroutine(UseSkillCoroutine());
    }

    public override void Update() { }

    public override void Exit() { }
    private IEnumerator UseSkillCoroutine()
    {
        int currentCount = 0;
        skillCount = Random.Range(3, 5);
        while (currentCount < skillCount)
        {
            currentCount++;
            boss.animator.CrossFade(SPELLA, 0.1f, 0, 0f);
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
        boss.spearCooldown = boss.spearMax;
        boss.skillIntervalCooldown = boss.skillIntervalColldownMax;
        boss.StateMachine.ChangeState(boss.MoveState);
    }
    public override void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "OnIndicator":
                GameObject indicator = Managers.Resource.Instantiate("Indicator_Spear", pooling: true);
                targetPos = boss.player.transform.position;
                
                indicator.transform.position = targetPos;
                break;
            case "OnAction":
                BossP1Spear spear = Managers.Resource.Instantiate("BossP1Spear", pooling: true).GetComponent<BossP1Spear>();
                spear.SetSpear(targetPos);
                break;
        }
    }
}
