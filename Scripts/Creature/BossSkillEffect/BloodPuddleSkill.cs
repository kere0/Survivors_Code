using UnityEngine;

public class BloodPuddleSkill : MonoBehaviour
{
    private float lifeTime = 7f;
    private float timer = 0f;
    private float damageTimer = 9999f;
    private ParticleSystem particle;
    private Collider[] tempColliders = new Collider[1];
    private float damage = 3f;
    private LayerMask playerLayerMask;
    private void Awake()
    {
        TryGetComponent(out particle);
        playerLayerMask = LayerMask.GetMask("Player");
    }
    private void OnEnable()
    {
        timer = 0f;
        damageTimer = 9999f;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    void Update()
    {
        UpdateLifetime();
        CheckUnitOverlap();
    }

    private void CheckUnitOverlap()
    {
        damageTimer += Time.deltaTime;
        bool shouldDamage = false;

        // 2. 1초가 넘었는지 체크
        if (damageTimer >= 1.0f)
        {
            shouldDamage = true;
            damageTimer = 0f; // 다시 리셋!
        }
        int count = Physics.OverlapSphereNonAlloc(transform.position, 3f, tempColliders, playerLayerMask);
        if (count > 0)
        {
            if (tempColliders[0].CompareTag("Player") == true)
            {
                CombatEvent combatEvent = new CombatEvent();
                combatEvent.Receiver = tempColliders[0].GetComponent<IDamageable>();
                if (shouldDamage == true)
                {
                    combatEvent.Damage = damage;
                }
                else
                {
                    combatEvent.Damage = 0;
                }
                combatEvent.DebuffType = DebuffType.Slow;
                combatEvent.Multiplier = 0.5f;
                CombatSystem.Instance.AddCombatEvent(combatEvent);
            }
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
}
