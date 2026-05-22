using System.Collections;
using UnityEngine;

public class BossP2ApearanceState : BaseBossState
{
    private bool isRuneStoneActive = false;
    private static readonly int STUN = Animator.StringToHash("Stun");

    public BossP2ApearanceState(BossMonster boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public override void Enter()
    {
        boss.collider.enabled = false;
        boss.isTransitioningPhase = true;
        boss.animator.CrossFade(STUN, 0.1f);
        
        BossArenaManager.Instance.OnAllRunesDestroyed += Phase2Start;
        boss.StartCoroutine(CenterToMoveCoroutine());
    }

    public override void Update()
    {
        if (isRuneStoneActive == true)
        {
            HpRegen();
        }
    }

    public override void Exit()
    {
    }
    // 처음 센터로 이동
    private IEnumerator CenterToMoveCoroutine()
    {
        Vector3 targetPos = BattleManager.Instance.bossArenaManager.offset;
        while (true)
        {
            Vector3 dir = targetPos - boss.transform.position;
            dir.y = 0;
            if (dir.sqrMagnitude <= 0.0001f) break;
            boss.transform.position += dir.normalized * (boss.speed * Time.deltaTime);
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            boss.transform.rotation = Quaternion.RotateTowards(boss.transform.rotation, lookRotation, 360f * Time.deltaTime);
            yield return null;
        }
        boss.transform.position = targetPos;
        Quaternion targetRotation = Quaternion.LookRotation(Vector3.back);
        while (Quaternion.Angle(boss.transform.rotation, targetRotation) > 0.1f)
        {
            boss.transform.rotation = Quaternion.RotateTowards(boss.transform.rotation, targetRotation, 360f * Time.deltaTime);
            yield return null;
        }
        // 마지막 각도 보정
        boss.transform.rotation = targetRotation;
        boss.shieldEffect.gameObject.SetActive(true);
        boss.shieldEffect.SendEvent("OnPlay");
        boss.animator.CrossFade(IDLE_LAND, 0.1f);
        isRuneStoneActive = true;
        BattleManager.Instance.bossArenaManager.ActiveRune();
    }

    private void HpRegen()
    {
        boss.CurrentHp = Mathf.Min(boss.CurrentHp + (10f *Time.deltaTime), boss.MaxHp);
        boss.OnHpChanged?.Invoke();
    }
    private void Phase2Start()
    {
        
        boss.StartCoroutine(P2StartCoroutine());
    }
    private IEnumerator P2StartCoroutine()
    {
        boss.currentPhase = 2;
        BossArenaManager.Instance.OnAllRunesDestroyed -= Phase2Start;
        boss.bossVisual.ApplyPhase2();
        boss.shieldEffect.SendEvent("OnStop");
        boss.animator.CrossFade(TO_FLY , 0.1f );
        yield return new WaitForSeconds(1.05f);
        boss.animator.CrossFade(BLEND_MOVE, 0.1f);
        yield return new WaitForSeconds(1f);
        boss.collider.enabled = true;
        boss.skillIntervalCooldown = 5f;
        boss.isTransitioningPhase = false;
        isRuneStoneActive = false;
        
        boss.shieldEffect.gameObject.SetActive(false);
        yield return null;
        stateMachine.ChangeState(boss.MoveState); 
    }
}
