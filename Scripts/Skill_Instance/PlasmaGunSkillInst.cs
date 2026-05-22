using UnityEngine;

public class PlasmaGunSkillInst : SkillInstance
{
    public PlasmaGunSkillInst()
    {
        weaponSkill = new PlasmaGun();
        skillType = SkillType.PlasmaGun;
        skillName = weaponSkill.skillData.skillName;
        skillIcon = Managers.Resource.Load<Sprite>(weaponSkill.skillData.iconName);
        skillCategory = weaponSkill.skillData.skillCategory;
        maxLevel = weaponSkill.skillData.maxLevel;
        description = weaponSkill.skillData.description;
    }
    public override void Apply(PlayerController player)
    {
        level++;
        weaponSkill.SetData(level);
        Managers.Data.PlayerDatas.skills[SkillType.PlasmaGun] = level;
    }
    public override void UseSkill(PlayerController player)
    {
        player.SetMainWeapon(weaponSkill);
    }
    public override void InitSkill(PlayerController player, int level)
    {
        this.level = level;
        weaponSkill.SetData(level);
    }
}
