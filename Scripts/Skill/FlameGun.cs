using UnityEngine;

public class FlameGun : WeaponSkill
{
    public FlameGun()
    {
        skillData = Managers.Resource.Load<WeaponSkillData>("FlameGun");
    }
    public override void SetData(int level)
    {
        int prevMaxAmmo = maxAmmo;
        damage = skillData.damage + level * 2f;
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
        reloadTime = skillData.reloadTime - level * 0.2f;
        interval = skillData.interval;
    }
    public override bool Fire(PlayerController player)
    {
        Flame flame = Managers.Resource.Instantiate("Flame", pooling: true).GetComponent<Flame>();
        flame.transform.position = player.GetMuzzle().position;
        flame.dir = player.aimDir.normalized;
        flame.transform.rotation = Quaternion.LookRotation(player.aimDir);
        float totalDamage = Managers.Data.PlayerDatas.EquipedItem.gun.value / 5f + damage;
        flame.damage = totalDamage ;
        CameraShakeManager.Instance.CameraShake(0.07f, 0.01f);
        SoundManager.Instance.PlaySFX("FlameGunSound", 0.1f, 0.7f);
        return true;
    }
}
    