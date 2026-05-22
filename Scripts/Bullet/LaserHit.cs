using UnityEngine;

public class LaserHit : MonoBehaviour
{
    // 일정 시간 후 풀에 들어감
    private ParticleSystem particle;
    private BaseCreature monster;
    protected float lifeTime = 0.5f;
    private float timer = 0f;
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
    private void Update()
    {
        UpdateLifetime();
        if (monster == null) return;
        transform.position = monster.GetComponent<BaseCreature>().GetHitPos().position;
    }
    public void SetOwner(BaseCreature creature)
    {
        this.monster = creature;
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
        monster = null;
    }
}
