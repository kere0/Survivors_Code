using System;
using UnityEngine;

public class BossBodyPart : MonoBehaviour, IDamageable
{
    public BossMonster owner; // 혹은 상위 스크립트

    public CreatureType CreatureType => owner.creatureType;
    public Collider Collider => owner.collider;
    public Vector3 Position => owner.transform.position;
    public Action OnHpChanged { get; set; }
    public Transform HitPos => owner.HitPos;
    public Action<float> OnTakeDamaged { get; set; }
    public float MaxHp { get; }
    public float CurrentHp { get; set; }

    public void TakeDamage(float amount)
    {
        // owner에게 전달
        owner.TakeDamage(amount);
    }
    public void ApplyDebuff(DebuffType debuffType, float multiplier)
    {
        owner.ApplyDebuff(debuffType, multiplier);
    }
}