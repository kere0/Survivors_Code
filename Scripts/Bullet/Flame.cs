using System;
using UnityEngine;

public class Flame : MonoBehaviour
{
    // 파티클 끝날 때 풀에 들어감
    public Vector3 dir;
    public float damage;
    private ParticleSystem particle;

    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Monster") == true)
        {
            CombatEvent combatEvent = new CombatEvent();
            combatEvent.Receiver = other.GetComponent<IDamageable>();
            combatEvent.Damage = damage;
            CombatSystem.Instance.AddCombatEvent(combatEvent);
        }
    }
    private void OnParticleSystemStopped()
    {
        Managers.Pool.ObjPush(gameObject);
    }
}
