using System.Collections;
using UnityEngine;

public class BossApearanceState : BaseBossState
{
    public BossApearanceState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.StartCoroutine(AppearanceCoroutine());
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        
    }
    private IEnumerator AppearanceCoroutine()
    {
        boss.animator.Play(IDLE_LAND);
        yield return new WaitForSeconds(5.5f);
        
        boss.animator.CrossFade(TO_FLY, 0.1f ); 
        boss.StartCoroutine(BattleManager.Instance.CameraDirectorCoroutine(PlayerController.Instance.transform, 11f, 2f, true, true));

        yield return new WaitForSeconds(1.05f);
        boss.animator.CrossFade(BLEND_MOVE, 0.1f);
        yield return new WaitForSeconds(1f);

        boss.skillIntervalCooldown = 5f;

        stateMachine.ChangeState(boss.MoveState); 
        PlayerController.Instance.isInCinematic = false;
    }
}
