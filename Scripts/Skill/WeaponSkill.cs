using UnityEngine;

public abstract class WeaponSkill
{
    public WeaponSkillData skillData;

    //public string name;
    protected float damage;
    protected int maxAmmo;
    protected float interval;
    protected float reloadTime;
    
    protected int currentAmmo;

    //protected float reloadTimer = 0f;
    //public bool isReloading = false;
    protected float attackRange;
    public virtual void SetData(int level)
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

        reloadTime = skillData.reloadTime - level * 0.05f;
        interval = skillData.interval - level * 0.02f;
    }

    public float GetDamage()
    {
        return damage;
    }
    public float GetInterval()
    {
        return interval;
    }

    public int GetCurrentAmmo()
    {
        return currentAmmo;
    }
    public int GetMaxAmmo()
    {
        return maxAmmo;
    }
    public float GetReloadTime()
    {
        return reloadTime;
    }
    public void Reload()
    {
        currentAmmo = maxAmmo;
    }
    public abstract bool Fire(PlayerController player);
    public virtual bool TryFire(PlayerController player)
    {
        bool isFire = Fire(player);
        if (isFire == false) return false;
        currentAmmo--;
        return true;
    }
}
