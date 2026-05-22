using System;
using UnityEngine;

public class LevelUpEffect : MonoBehaviour
{
    private ParticleSystem particle;
    private IDamageable creature;
    protected float lifeTime = 1.5f;
    private float timer = 0f;
    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        timer = 0;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    private void Update()
    {
        transform.position = creature.HitPos.position;
        UpdateLifetime();
    }
    private void UpdateLifetime()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Managers.Pool.ObjPush(gameObject);
        }
    }
    public void SetOwner(IDamageable creature)
    {
        this.creature = creature;
        transform.position = creature.HitPos.position;
    }
    private void OnDisable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        creature = null;
    }
}