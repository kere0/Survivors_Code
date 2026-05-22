using System;
using UnityEngine;

public class BloodEffect : MonoBehaviour
{
    private ParticleSystem particle;
    protected float lifeTime = 2f;
    private float timer = 0f;
    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    private void Update()
    {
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
    public void Init(Vector3 pos, Vector3 dir)
    {
        transform.position = pos;
        transform.rotation = Quaternion.LookRotation(dir);
    }

    private void OnDisable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
