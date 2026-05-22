using System;
using UnityEngine;

public class BossP1Laser : MonoBehaviour
{
    private float lifeTime = 1f;
    private float timer;
    private Collider[] tempColliders = new Collider[1];
    private LayerMask playerLayerMask;
    private ParticleSystem particle;
    bool shouldDamage = false;
    
    private float laserWidth = 1f;    // X축 (가로)
    private float laserHeight = 15f;  // Y축 (세로)
    private float laserDepth = 3f;    // Z축 (두께)
    private void Awake()
    {
        TryGetComponent(out particle);
        playerLayerMask = LayerMask.GetMask("Player");
    }
    private void OnEnable()
    {
        timer = 0f;
        shouldDamage = false;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }

    private void Update()
    {
        UpdateLifetime();
        if (timer < 0.5f && shouldDamage == false)
        {
            CheckLaser();
        }
    }

    private void UpdateLifetime()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Managers.Pool.ObjPush(gameObject);
        }
    }
    private void CheckLaser()
    {
        Vector3 center = transform.position + transform.up * (laserHeight / 2f);
        
        Vector3 halfExtents = new Vector3(laserWidth / 2f, laserHeight / 2f, laserDepth / 2f);
        
        int count = Physics.OverlapBoxNonAlloc(center, halfExtents, tempColliders, transform.rotation, playerLayerMask);

        if (count > 0)
        {
            if (tempColliders[0].CompareTag("Player") == true)
            {
                CombatEvent combatEvent = new CombatEvent();
                combatEvent.Receiver = tempColliders[0].GetComponent<IDamageable>();
                combatEvent.Damage = 20;
                CombatSystem.Instance.AddCombatEvent(combatEvent);
                shouldDamage = true;
            }
        }
    }
    private void OnDrawGizmos()
    {
        float laserWidth = 1f;    // X축
        float laserHeight = 15f;  // Y축
        float laserDepth = 3;    // Z축
        Gizmos.color = Color.green;
        
        // 오브젝트의 좌표계로 고정
        Gizmos.matrix = transform.localToWorldMatrix;
        
        Vector3 localCenter = Vector3.up * (laserHeight / 2f);
        Vector3 size = new Vector3(laserWidth, laserHeight, laserDepth);

        Gizmos.DrawWireCube(localCenter, size);
    }
}
