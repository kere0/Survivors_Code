using System;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    // 사정거리 넘어가면 사라짐
    [HideInInspector] private Vector3 dir;
    [HideInInspector] private float damage;
    private float speed = 7f;
    [Header("Distance Settings")]
    private float maxDistanceSqr;  // 사정거리의 제곱값
    private Vector3 startPosition; // 발사 시점의 위치
    
    private ParticleSystem particle;
    private void Awake()
    {
        TryGetComponent(out particle);
    }
    private void OnEnable()
    {
        startPosition = transform.position;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Play(true);
    }
    private void Update()
    {
        transform.position += dir * (speed * Time.deltaTime);
        CheckDistance();
    }
    public void InitFireBall(Vector3 direction, float dist, float dmg, float speed)
    {
        dir = direction;
        damage = dmg;
        startPosition = transform.position; // 여기서 초기 위치 저장
        maxDistanceSqr = dist * dist;
        this.speed = speed;
    }
    private void CheckDistance()
    {
        // (현재위치 - 시작위치).sqrMagnitude
        if ((transform.position - startPosition).sqrMagnitude >= maxDistanceSqr)
        {
            Managers.Pool.ObjPush(gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            CombatEvent combatEvent = new CombatEvent();
            combatEvent.Receiver = other.GetComponent<IDamageable>();
            combatEvent.Damage = damage;
            //GameObject hitEffect = Managers.Resource.Instantiate("AK47_Hit", pooling: true);
            //hitEffect.transform.position = other.GetComponent<IDamageable>().HitPos.position;
            CombatSystem.Instance.AddCombatEvent(combatEvent);
            Managers.Pool.ObjPush(gameObject);
        }
    }
}
