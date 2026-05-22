using System;
using UnityEngine;

public class AutoAttackComponent
{
    private PlayerController player;
    private float timer = 9999f;
    public WeaponSkill skill;
    public bool isMainWeapon = false;
    public Action<float> OnFire;
    private bool isReloading = false;
    public AutoAttackComponent(PlayerController player)
    {
        this.player = player;
    }
    public void Update()
    {
        if (skill == null || player.isMaintenance == true || player.isInCinematic == true) return;
        
        // 1. 장전 로직 (탄약이 없으면 장전부터 수행)
        if (skill.GetCurrentAmmo() <= 0)
        {
            if (isReloading == false && isMainWeapon == true)
            {
                isReloading = true;
                SoundManager.Instance.PlaySFX("ReloadSound", 0.1f);
            }
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / skill.GetReloadTime());
            if(isMainWeapon == true)
                UI_HUD.Instance.OnFire?.Invoke(progress, 1f);
            if (timer >= skill.GetReloadTime())
            {
                if (isMainWeapon == true)
                {
                    UI_HUD.Instance.OnFire?.Invoke(1f, 1f);
                    isReloading = false;
                }
                skill.Reload();
                timer = skill.GetInterval() - 0.5f; // 장전 끝나고 1초 뒤에
            }
            return; 
        }
        timer += Time.deltaTime;
        if (timer >= skill.GetInterval())
        {
            if (skill.TryFire(player))
            {
                timer = 0f;
                if (isMainWeapon == true)
                {
                    OnFire.Invoke(skill.GetInterval());
                    UI_HUD.Instance.OnFire.Invoke(skill.GetCurrentAmmo(), skill.GetMaxAmmo());
                }
            }
        }
    }
    public void SetWeapon(WeaponSkill skill)
    {
        this.skill = skill;
        skill.Reload();
        if (isMainWeapon == true)
        {
            UI_HUD.Instance.OnFire.Invoke(skill.GetCurrentAmmo(), skill.GetMaxAmmo());
            timer = 0f;
        }
    }
}
