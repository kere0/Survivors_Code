using System;
using UnityEngine;
using UnityEngine.UIElements;

public interface IDamageable
{
    public CreatureType CreatureType { get; }
    public Collider Collider { get; }
    public Vector3 Position { get; }
    public Action OnHpChanged { get; set; }
    public Transform HitPos { get; }
    public Action<float> OnTakeDamaged { get; set; }

    public float MaxHp  { get;}
    public float CurrentHp  { get; set; }
    public void TakeDamage(float damage);
    public void ApplyDebuff(DebuffType debuffType, float multiplier);
}
