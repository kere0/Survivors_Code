using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossP2BloodPuddleSkillState : BaseBossState
{
    private List<Vector3> targetPosList = new List<Vector3>();
    private int skillCount = 3;
    public BossP2BloodPuddleSkillState(BossMonster boss, BossStateMachine stateMachine)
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
        
    }

    public override void Exit()
    {
        
    }
    private IEnumerator UseSkillCoroutine()
    {
        int currentCount = 0;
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
        boss.puddleCooldown = boss.puddleMax;
        boss.skillIntervalCooldown = boss.skillIntervalColldownMax;
        boss.StateMachine.ChangeState(boss.MoveState);
    }
    public override void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "OnIndicator":
                int puddleCount = Random.Range(2, 5);
                for (int i = 0; i < puddleCount; i++)
                {
                    GameObject indicator = Managers.Resource.Instantiate("Indicator_BloodPuddle", pooling: true);

                    Vector3 targetPos = BattleManager.Instance.bossArenaManager.GetRandomPosInArena(3);
                    targetPosList.Add(targetPos);
                    indicator.transform.position = targetPos;
                }
                
                break;
            case "OnAction":
                foreach (Vector3 targetPos in targetPosList)
                {
                    GameObject bloodPuddle = Managers.Resource.Instantiate("BossP2BloodPuddle", pooling: true);
                    Vector3 finalPos = targetPos;
                    finalPos.y = 0.1f;
                    bloodPuddle.transform.position = finalPos;
                }
                targetPosList.Clear();
                break;
        }
    }
}
