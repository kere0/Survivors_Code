using UnityEngine;

public class DefaultGunSkillInst : SkillInstance
{
    public DefaultGunSkillInst()
    {
        weaponSkill = new DefaultGun();
        skillType = SkillType.DefaultGun;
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
        Managers.Data.PlayerDatas.skills[SkillType.DefaultGun] = level;
    }
    public override void UseSkill(PlayerController player)
    {
        player.SetMainWeapon(weaponSkill);
    }
    // 있는 데이터 가져올 때
    public override void InitSkill(PlayerController player, int level)
    {
        this.level = level;
        weaponSkill.SetData(level);
    }
}
