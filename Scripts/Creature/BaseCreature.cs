using System;
using UnityEngine;

public enum CreatureType
{
    player,
    NormalMonster,
    EliteMonster,
    BossMonster
}
public class BaseCreature : MonoBehaviour, IDamageable
{
    public CreatureType creatureType;
    public Collider collider;
    // 지울거
    public Animator animator;
    // public CreatureAnimation animation;
    protected float maxHp;
    protected float currentHp;
    public float speed;
    private Action onHpChange;
    private Action<float> onTakeDamage;
    public Transform hitPos;
    public bool isDead;
    
    // 슬로우 관련 변수
    public float slowTimer = 0f;
    public float currentSlowMultiplier = 1f;
    // 넉백
    public bool isKnockback = false;
    public float knockTime = 1f;
    public float knockPower = 5f;
    public Vector3 knockDir;
    public float elapsed = 0f;
    
    #region IDamageAble
    public virtual float MaxHp => maxHp;
    public float CurrentHp
    {
        get => currentHp;
        set => currentHp = value;
    }

    public CreatureType CreatureType => creatureType;
    public Collider Collider => collider;
    public Vector3 Position => transform.position;

    public Transform HitPos => hitPos;

    public Action<float> OnTakeDamaged
    {
        get => onTakeDamage;
        set => onTakeDamage = value;
    }

    public Action OnHpChanged
    {
        get => onHpChange;
        set => onHpChange = value;
    }
    
    #endregion

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        TryGetComponent(out collider);
        // TryGetComponent(out animation);
    }
    public virtual void ApplyKnockback(Vector3 knockDir, float knockPower, float duration)
    {
        this.knockDir = knockDir;
        this.knockPower = knockPower;
        knockTime = duration;
        elapsed = 0f;
    }
    public void ApplyDebuff(DebuffType debuffType, float multiplier)
    {
        if (debuffType == DebuffType.Slow)
        {
            currentSlowMultiplier = Mathf.Max(0.1f, 1f - multiplier);
            slowTimer = 0.1f; // 웅덩이 위에 있는 동안 계속 리셋됨
        }
    }
    public virtual void TakeDamage(float damage)
    {
        if (isDead == true) return;
        if (currentHp > 0)
        {
            currentHp -= damage;
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
        }
        if (currentHp <= 0)
        {
            Die();
        }
    }
    public Transform GetHitPos()
    {
        return hitPos;
    }
    protected virtual void Die() { }

}
