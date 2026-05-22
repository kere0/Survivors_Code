using UnityEngine;

public class ShotGun : WeaponSkill
{
    private int bulletCount;
    private float spreadAngle;
    private float maxDistance = 7f;
    public ShotGun()
    {
        skillData = Managers.Resource.Load<WeaponSkillData>("ShotGun");
    }
    public override bool Fire(PlayerController player)
    {
        for (int i = 0; i < bulletCount; i++)
        {
            // 1. 총알마다 부여할 회전 각도 계산
            float angleStep = spreadAngle / (bulletCount - 1);
            float currentAngle = (angleStep * i) - (spreadAngle / 2f);

            // 2. aimDir를 Y축 기준으로 currentAngle만큼 회전시킨 방향 구하기
            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            Vector3 fireDir = rotation * player.aimDir.normalized;

            // 3. 생성 및 발사
            GameObject go = Managers.Resource.Instantiate("AK47_Bullet", pooling: true);
            go.transform.position = player.GetMuzzle().position;
            Bullet bullet = go.GetComponent<Bullet>();
            BulletMuzzle muzzle = Managers.Resource.Instantiate("AK47_Muzzle", pooling: true).GetComponent<BulletMuzzle>();
            muzzle.Init(player, player.GetMuzzle().position,  player.aimDir.normalized);
            float totalDamage = Managers.Data.PlayerDatas.EquipedItem.gun.value + damage;
            bullet.InitBullet(fireDir, maxDistance, totalDamage);
        }
        CameraShakeManager.Instance.CameraShake(0.1f);
        SoundManager.Instance.PlaySFX("ShotGunSound", 0.1f);

        return true;
    }
    public override void SetData(int level)
    {
        int prevMaxAmmo = maxAmmo;
        damage = skillData.damage + level;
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
        interval = skillData.interval - level * 0.02f;
        bulletCount = level * 2 + 1;
        spreadAngle = 20f + level * 10f; // 전체 부채꼴 각도 (30도 범위 내에서 발사)

    }
}
