using UnityEngine;

public class LaserMuzzle : MonoBehaviour
{
    // 파티클 끝나면 풀에 들어감
    private ParticleSystem particle;
    private PlayerController player;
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
        if (player == null) return;
        transform.position = player.GetComponent<PlayerController>().GetMuzzle().position;
    }
    public void SetOwner(PlayerController player)
    {
        this.player = player;
    }
    private void OnDisable()
    {
        player = null;
    }
    private void OnParticleSystemStopped()
    {
        Managers.Pool.ObjPush(gameObject);
    }
}
