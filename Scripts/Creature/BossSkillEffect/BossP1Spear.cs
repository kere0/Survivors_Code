using System;
using System.Threading;
using DG.Tweening;
using UnityEngine;

public class BossP1Spear : MonoBehaviour
{
    private Tween delayTween;
    private Vector3 defaultRotation = new Vector3(90f, 0, 0);
    private ParticleSystem particle;

    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        transform.rotation = Quaternion.Euler(defaultRotation);
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
        transform.DOKill();
    }

    private void LandingImpact()
    {
        GameObject landingImpact = Managers.Resource.Instantiate("BossP1SpearLandingImpact", pooling: true);
        Vector3 finalPos = transform.position;
        finalPos.y = 0;
        landingImpact.transform.position = finalPos;
    }
    public void SetSpear(Vector3 pos)
    {
        pos.y = 25.5f;
        transform.position = pos;
        transform.DOMove(new Vector3(transform.position.x, 6.65f, transform.position.z), 0.2f)
            .OnComplete(() =>
            {
                LandingImpact();
                delayTween = DOVirtual.DelayedCall(1f, () => Managers.Pool.ObjPush(gameObject));
            });
    }
    private void OnDisable()
    {
        transform.DOKill();
        delayTween?.Kill();
    }
}
