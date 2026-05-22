using System;
using UnityEngine;

public class Laser : MonoBehaviour
{
    // 일정 시간 후 풀에 들어감
    [HideInInspector] public Vector3 dir;
    [HideInInspector] public float damage;
    private int targetSpawnId;
    public LineRenderer line;
    protected float lifeTime = 0.5f;
    private float timer = 0f;
    public BaseCreature owner;
    public BaseMonster target;
    private void Awake()
    {
        TryGetComponent(out line);
    }

    private void OnEnable()
    {
        line.positionCount = 2;
        line.enabled = true;
    }
    private void Update()
    {
        UpdateLifetime();
        if (owner == null) return;
        switch (owner.creatureType)
        {
            case  CreatureType.player:
                line.SetPosition(0, owner.GetComponent<PlayerController>().GetMuzzle().position);
                line.SetPosition(1, target.hitPos.position);
                break;
            default:
                line.SetPosition(0, owner.hitPos.position);
                line.SetPosition(1, target.hitPos.position);
                break;
        }
    }
    public void SetOwner(BaseCreature owner, BaseMonster target)
    {
        this.owner = owner;
        this.target = target;
        targetSpawnId = target.spawnId;
    }
    private void UpdateLifetime()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Managers.Pool.ObjPush(gameObject);
        }
    }
    private void OnDisable()
    {
        owner = null;
        target = null;
        timer = 0f;
        line.enabled = false;
        line.positionCount = 0;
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
