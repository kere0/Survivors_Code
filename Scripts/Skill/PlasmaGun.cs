using System.Collections.Generic;
using UnityEngine;

public class PlasmaGun : WeaponSkill
{
    // private int currentAmmo = 5;
    // private int maxAmmo = 5;
    // private float reloadTime = 2f;
    // private float reloadTimer = 0f;
    // private float interval = 0.5f;
    // private bool isReloading = false;
    public int targetCount = 2;
    public PlasmaGun()
    {
        skillData = Managers.Resource.Load<WeaponSkillData>("PlasmaGun");
        attackRange = 7f;
    }

    public override bool Fire(PlayerController player)
    {
        // 재귀를 통해 구현
        bool result = FireChainLaser(player, 1);
        if (result == true)
        {
            SoundManager.Instance.PlaySFX("LaserSound", 5f, 0.7f);
        }
        return result;
    }
    private bool FireChainLaser(BaseCreature owner, int currentChain)
    {
        int maxChain = 3;
        Vector3 startPos = Vector3.zero;
        Vector3 bulletDir = Vector3.zero;
        
        BaseMonster[] targets = GetNearestTargets(owner, targetCount);
        
        BaseMonster mainTarget = null;
        for (int i = 0; i < targetCount; i++)
        {
            if (targets[i] != null)
            {
                mainTarget = targets[i]; 
                break;
            }
        }
        if (mainTarget == null || maxChain < currentChain) return false;
        for (int i = 0; i < targetCount; i++)
        {
            BaseMonster target = targets[i] ?? mainTarget;
            switch (owner.creatureType)
            {
                case CreatureType.player:
                    PlayerController player = owner.GetComponent<PlayerController>();
                    startPos = player.GetMuzzle().position;
                    bulletDir = player.aimDir.normalized;
                    LaserMuzzle muzzle = Managers.Resource.Instantiate("Laser_Muzzle", pooling: true).GetComponent<LaserMuzzle>();
                    muzzle.SetOwner(player);
                    muzzle.transform.position = player.GetMuzzle().position;
                    break;
                default:
                    startPos = owner.hitPos.position;
                    bulletDir = (target.transform.position - owner.transform.position).normalized;
                    break;
            }
            GameObject go = Managers.Resource.Instantiate("Laser", pooling: true);
            go.transform.position = startPos;
            Laser laser = go.GetComponent<Laser>();
            laser.SetOwner(owner, target);
            laser.dir = bulletDir;
            
            laser.transform.rotation = Quaternion.LookRotation(bulletDir);
            float totalDamage = Managers.Data.PlayerDatas.EquipedItem.gun.value / 2f + damage;
            laser.damage = totalDamage;
            // 레이저 세팅
            
            laser.line.SetPosition(0, startPos);
            laser.line.SetPosition(1, target.hitPos.transform.position);
            laser.GetDamage(target.Collider);
            LaserHit laserHit = Managers.Resource.Instantiate("Laser_Hit", pooling: true).GetComponent<LaserHit>();
            laserHit.transform.position = target.hitPos.position;
            laserHit.SetOwner(target);
            FireChainLaser(target, currentChain + 1);
        }
        
        return true;
    }
    private BaseMonster[] GetNearestTargets(BaseCreature start, int count)
    {
        BaseMonster[] targets = new BaseMonster[count];
        float[] dists = new float[count];
        // 초기화
        for (int i = 0; i < count; i++)
        {
            dists[i] = float.MaxValue;
        }
        // 가장 가까운 몬스터 찾기
        foreach (BaseMonster monster in GridManager.Instance.GetNeighborMonsters(start.transform.position, attackRange))
        {
            if (start == monster) continue;
            if (monster.creatureType == CreatureType.BossMonster)
            {
                if (monster.GetComponent<BossMonster>().isTransitioningPhase == true)
                {
                    continue;
                }
            }
            float distSqr = (monster.transform.position - start.transform.position).sqrMagnitude;
            if (distSqr <= attackRange * attackRange)
            {
                // 가장 먼 자리 찾기
                int worstIndex = -1;
                float worstDist = -1f;
                for (int i = 0; i < count; i++)
                {
                    if (dists[i] > worstDist)
                    {
                        worstDist = dists[i];
                        worstIndex = i;
                    }
                }
                // 지금 애가 더 가까우면 교체
                if (distSqr < worstDist)
                {
                    dists[worstIndex] = distSqr;
                    targets[worstIndex] = monster;
                }   
            }
        }
        return targets;
    }
    public override void SetData(int level)
    {
        int prevMaxAmmo = maxAmmo;
        damage = skillData.damage + level * 1.5f;
        maxAmmo = skillData.maxAmmo + level;
        // 처음 생성될 때
        if (prevMaxAmmo <= 0)
        {
            currentAmmo = maxAmmo;
        }
        else
        {
            int plusAmmo = maxAmmo - prevMaxAmmo;
            currentAmmo += plusAmmo;
        }

        reloadTime = skillData.reloadTime - level * 0.05f;
        interval = skillData.interval - level * 0.005f;
    }
 }

