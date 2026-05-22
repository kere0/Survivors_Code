using System;
using UnityEngine;

public class BulletMuzzle : MonoBehaviour
{
    private ParticleSystem particle;
    private PlayerController player;
    protected float lifeTime = 1.5f;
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
        if (player == null) return;
        transform.position = player.GetMuzzle().position;
        UpdateLifetime();
    }

    public void Init(PlayerController player, Vector3 pos, Vector3 rotation)
    {
        this.player = player;
        transform.position = pos;
        transform.rotation =  Quaternion.LookRotation(rotation);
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
        player = null;
    }
}
