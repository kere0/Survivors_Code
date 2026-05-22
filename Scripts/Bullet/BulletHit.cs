using UnityEngine;

public class BulletHit : MonoBehaviour
{
    private ParticleSystem particle;
    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    public void Init(Vector3 pos, Vector3 dir)
    {
        transform.position = pos;
        transform.rotation = Quaternion.LookRotation(dir);
    }
    private void OnParticleSystemStopped()
    {
        Managers.Pool.ObjPush(gameObject);
    }
}
