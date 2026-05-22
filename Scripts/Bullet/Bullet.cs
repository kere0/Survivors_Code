using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // 사정거리 넘어가면 사라짐
    private Vector3 dir;
    private float damage;
    private float bulletSpeed = 35f;
    [Header("Distance Settings")]
    //public float bulletMaxDistance = 5f; // 총알 사정거리
    private float maxDistanceSqr;  // 사정거리의 제곱값
    private Vector3 startPosition; // 발사 시점의 위치
    
    private TrailRenderer trail;
    private bool isDamaged = false;
    private void Awake()
    {
        TryGetComponent(out trail);
    }

    private void OnEnable()
    {
        startPosition = transform.position;
        isDamaged = false;
    }
    
    private void Update()
    {
        transform.position += dir * (bulletSpeed * Time.deltaTime);
        CheckDistance();
    }
    public void InitBullet(Vector3 direction, float dist, float dmg)
    {
        dir = direction;
        damage = dmg;
        startPosition = transform.position; // 여기서 초기 위치 저장
        maxDistanceSqr = dist * dist;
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
        if (other.CompareTag("Monster") == true)
        {
            isDamaged = true;
            IDamageable monster = other.GetComponent<IDamageable>();
            CombatEvent combatEvent = new CombatEvent();
            combatEvent.Receiver = monster;
            combatEvent.Damage = damage;
            BulletHit hitEffect = Managers.Resource.Instantiate("AK47_Hit", pooling: true).GetComponent<BulletHit>();
            if (monster.CreatureType == CreatureType.NormalMonster)
            {
                BloodEffect bloodEffect = Managers.Resource.Instantiate("BloodEffect", pooling: true).GetComponent<BloodEffect>();
                bloodEffect.Init(monster.HitPos.position, dir);
            }
            else if(monster.CreatureType == CreatureType.EliteMonster || monster.CreatureType == CreatureType.BossMonster)
            {
                BloodEffect bloodEffect = Managers.Resource.Instantiate("BigBloodEffect", pooling: true).GetComponent<BloodEffect>();
                bloodEffect.Init(monster.HitPos.position, dir);
            }
            hitEffect.Init(monster.HitPos.position, dir);
            CombatSystem.Instance.AddCombatEvent(combatEvent);
            Managers.Pool.ObjPush(gameObject);
        }
    }
    private void OnDisable()
    {
        trail.Clear();
    }
}
