using UnityEngine;

public class DefaultGun : WeaponSkill
{
    private float maxDistance = 7f;
    public DefaultGun()
    {
        skillData = Managers.Resource.Load<WeaponSkillData>("DefaultGun");
    }
    public override bool Fire(PlayerController player)
    {
        GameObject go = Managers.Resource.Instantiate("AK47_Bullet", pooling: true);
        go.transform.position = player.GetMuzzle().position;
        Bullet bullet = go.GetComponent<Bullet>();
        BulletMuzzle muzzle = Managers.Resource.Instantiate("AK47_Muzzle", pooling: true).GetComponent<BulletMuzzle>();
        muzzle.Init(player, player.GetMuzzle().position,  player.aimDir.normalized);
        float totalDamage = Managers.Data.PlayerDatas.EquipedItem.gun.value + damage;
        bullet.InitBullet(player.aimDir.normalized, maxDistance, totalDamage);
        CameraShakeManager.Instance.CameraShake(0.1f);
        SoundManager.Instance.PlaySFX("DefaultGunSound", 0.05f);
        return true;
    }
}
