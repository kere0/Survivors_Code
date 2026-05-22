using UnityEngine;

public class BossP1LaserIndicator : MonoBehaviour
{
    private float lifeTime = 1f;
    private float timer = 0f;
    private ParticleSystem particle;
    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        timer = 0f;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    void Update()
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
}
