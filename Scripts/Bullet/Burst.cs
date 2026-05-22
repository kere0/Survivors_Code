using UnityEngine;

public class Burst : MonoBehaviour
{
    // 파티클 끝날 때 풀에 들어감
    [HideInInspector] public Vector3 dir;
    [HideInInspector] public float damage;
    private ParticleSystem particle;

    private void Awake()
    {
        TryGetComponent(out particle);
    }

    private void OnParticleSystemStopped()
    {
        Managers.Pool.ObjPush(gameObject);
    }
    private void OnEnable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    public void GetDamage(Collider other)
    {
        if (other.CompareTag("Monster") == true)
        {
            CombatEvent combatEvent = new CombatEvent();
            combatEvent.Receiver = other.GetComponent<IDamageable>();
            combatEvent.Damage = damage;
            CombatSystem.Instance.AddCombatEvent(combatEvent);
        }
    }
}
