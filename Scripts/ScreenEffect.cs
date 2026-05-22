using System;
using UnityEngine;

public class ScreenEffect : MonoBehaviour
{
    public ParticleSystem screenEffect;
    public float fallbackDistance = 0.05f;
    public float lifeTime = 1f;
    private float timer = 0f;
    private void Awake()
    {
        TryGetComponent(out screenEffect);
    }
    private void Start()
    {
        Camera cam = Camera.main;
        if (cam == null || screenEffect == null) return;

        // 1. 위치 잡기
        transform.SetParent(cam.transform);
        transform.localPosition = Vector3.forward * fallbackDistance;
        transform.localRotation = Quaternion.identity;

        // 2. 크기 계산
        float fovRad = cam.fieldOfView * Mathf.Deg2Rad;
        float height = 2f * fallbackDistance * Mathf.Tan(fovRad * 0.5f);
        float width = height * cam.aspect;
        
        var shape = screenEffect.shape;
        shape.scale = new Vector3(width, height, 1f);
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
            gameObject.SetActive(false);
        }
    }
    public void StartEffect()
    {
        timer = 0;
        screenEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        screenEffect.Play(true);
    }
}
