using System;
using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class BearMonster : BaseMonster
{
    [SerializeField] private Transform castPos;
    [SerializeField] private ParticleSystem indicatorParticle;

    private Vector3 targetPos;
    private Coroutine dashCoroutine;
    private Coroutine dashAnimCoroutine;
    public static readonly int JUMPREADY = Animator.StringToHash("JumpReady");
    public static readonly int JUMPSTART = Animator.StringToHash("JumpStart");
    public static readonly int JUMPLOOP = Animator.StringToHash("JumpLoop");
    public static readonly int JUMPEND = Animator.StringToHash("JumpEnd");

    protected override void Start()
    {
        indicatorParticle.gameObject.SetActive(false);
    }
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
            case State.Dash:
                break;
        }
    }
    private void MoveState()
    {
        float distSqr = (player.transform.position - transform.position).sqrMagnitude;
        Move();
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
        dashCoroutine = StartCoroutine(DashCoroutine());
    }
    private IEnumerator DashCoroutine()
    {
        isAttacking = true;
        animator.CrossFade(JUMPREADY, 0.1f);

        Rotate();
        indicatorParticle.gameObject.SetActive(true);
        indicatorParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        indicatorParticle.Play();
        // 1. 방향 결정 및 화살표 표시
        Vector3 dashDirection = (player.transform.position - transform.position).normalized;
        Vector3 targetPos = transform.position + dashDirection * 10;

        // 2. 기 모으기 (예고 시간)
        yield return new WaitForSeconds(1f);
        animator.Play(JUMPSTART);
        indicatorParticle.gameObject.SetActive(false);
        float dashSpeed = 13f;
        dashAnimCoroutine = StartCoroutine(JumpAnimationSequence());
        // 3. 돌진 시작
        while (Vector3.Distance(transform.position, targetPos) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, dashSpeed * Time.deltaTime);
            
            yield return null;
        }
        DashEnd();
        dashCoroutine = null;
        dashAnimCoroutine = null;
    }
    private void DashEnd()
    {
        isAttacking = false;
        indicatorParticle.gameObject.SetActive(false);
        timer = 0f;
        state = State.Move;
        animator.CrossFade(BLENDMOVE, 0.1f);
        animator.SetFloat(AnimHash.MOVE, 0);
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }
        if (dashAnimCoroutine != null)
        {
            StopCoroutine(dashAnimCoroutine);
            dashAnimCoroutine = null;
        }
    }
    private IEnumerator JumpAnimationSequence()
    {
        // 이동 시작 후 0.2초 뒤에 루프로 변경
        yield return new WaitForSeconds(0.2f);
        animator.CrossFade(JUMPLOOP, 0.05f);
        
        yield return new WaitForSeconds(0.2f);
        animator.CrossFade(JUMPEND, 0.05f);
    }
    public override void ApplyKnockback(Vector3 knockDir, float knockPower, float duration)
    {
        DashEnd();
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
