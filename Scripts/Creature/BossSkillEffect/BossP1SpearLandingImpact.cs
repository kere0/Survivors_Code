using System;
using UnityEngine;

public class BossP1SpearLandingImpact : MonoBehaviour
{
    private float lifeTime = 1f;
    private float timer;
    private Collider[] tempColliders = new Collider[1];
    private LayerMask playerLayerMask;
    private bool shouldDamage = false;
    private ParticleSystem particle;
    private void Awake()
    {
        TryGetComponent(out particle);

        playerLayerMask = LayerMask.GetMask("Player");
    }
    private void OnEnable()
    {
        timer = 0;
        shouldDamage = false;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
        CameraShakeManager.Instance.CameraShake(0.5f , 0.5f);

    }
    
    private void Update()
    {
        UpdateLifetime();
        Explode();
    }
    private void UpdateLifetime()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Managers.Pool.ObjPush(gameObject);
        }
    }
    private void Explode()
    {
        if (shouldDamage == true) return;
        int count = Physics.OverlapSphereNonAlloc(transform.position, 2.5f, tempColliders, playerLayerMask);
        if (count > 0)
        {
            if (tempColliders[0].CompareTag("Player") == true)
            {
                CombatEvent combatEvent = new CombatEvent();
                combatEvent.Receiver = tempColliders[0].GetComponent<IDamageable>();
                combatEvent.Damage = 15;
                CombatSystem.Instance.AddCombatEvent(combatEvent);
                shouldDamage = true;
            }
        }
    }
    private void OnDrawGizmos()
    {
        // 1. 색상 설정 (원하는 색으로!)
        Gizmos.color = Color.yellow;
        // 2. 현재 오브젝트 위치에 반지름 3f짜리 와이어(선)로 된 구체를 그립니다.
        Gizmos.DrawWireSphere(transform.position, 2.5f);
    }
}
