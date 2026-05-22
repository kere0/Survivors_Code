using System.Collections.Generic;
using UnityEngine;

public class TargetBurst : WeaponSkill
{
    private int maxMonster;
    public TargetBurst()
    {
        skillData = Managers.Resource.Load<WeaponSkillData>("TargetBurst");
        attackRange = 10f;
    }
    public override bool Fire(PlayerController player)
    {
        List<BaseMonster> monsters = new List<BaseMonster>();
        foreach (BaseMonster monster in GridManager.Instance.GetNeighborMonsters(player.transform.position, attackRange))
        {
            float distSqr = (monster.transform.position - player.transform.position).sqrMagnitude;
            if (distSqr <= attackRange * attackRange)
            {
                monsters.Add(monster);
                if(monsters.Count >= maxMonster) break;
            }
        }
        foreach (BaseMonster target in monsters)
        {
            GameObject go = Managers.Resource.Instantiate("Burst", pooling: true);
            go.transform.position = target.transform.position;
            Burst bullet = go.GetComponent<Burst>();
            float totalDamage = Managers.Data.PlayerDatas.EquipedItem.gun.value + damage;
            bullet.damage = totalDamage ;
            bullet.GetDamage(target.Collider);
        }
        if (monsters.Count == 0) return false;
        CameraShakeManager.Instance.CameraShake(0.3f , 0.5f);
        SoundManager.Instance.PlaySFX("TargetBurstSound", 0.1f);
        return true;
    }
    public override void SetData(int level)
    {
        int prevMaxAmmo = maxAmmo;
        damage = skillData.damage + level;
        maxAmmo = skillData.maxAmmo;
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
        reloadTime = skillData.reloadTime - level * 0.2f;
        interval = skillData.interval - level * 0.02f;
        maxMonster = level + 2;
    }
}
