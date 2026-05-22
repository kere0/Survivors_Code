using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class WarpEffect : MonoBehaviour
{
    private ParticleSystem warpEffect;
    [SerializeField] private GameObject groundEffect1;
    [SerializeField] private GameObject groundEffect2;
    [SerializeField] private GameObject groundEffect3;
    private Coroutine shakeCoroutine;
    private float lifeTime = 3f;
    private float timer = 0;
    private void Awake()
    {
        TryGetComponent(out warpEffect);
    }
    private void OnEnable()
    {
        timer = 0;
        warpEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    public void StartEffect(Vector3 pos, float time)
    {
        pos.y = 19f;
        lifeTime = time;
        warpEffect.transform.position = pos;
        warpEffect.Play();
        warpEffect.transform.DOMoveY(0f, 0.7f).SetEase(Ease.OutQuad).OnComplete(ActiveGroundEffect);
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > lifeTime)
        {
            warpEffect.gameObject.SetActive(false);
        }
    }
    private void ActiveGroundEffect()
    {
        groundEffect1.gameObject.SetActive(true);
        groundEffect2.gameObject.SetActive(true);
        groundEffect3.gameObject.SetActive(true);
        shakeCoroutine = StartCoroutine(GroundShake());
    }

    private IEnumerator GroundShake()
    {
        WaitForSeconds wait = new WaitForSeconds(0.135f);
        while (true)
        {
            CameraShakeManager.Instance.CameraShake(0.25f, 0.135f);
            yield return wait;
        }
    }
    private void OnDisable()
    {
        warpEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        groundEffect1.gameObject.SetActive(false);
        groundEffect2.gameObject.SetActive(false);
        groundEffect3.gameObject.SetActive(false);
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }
    }
}
