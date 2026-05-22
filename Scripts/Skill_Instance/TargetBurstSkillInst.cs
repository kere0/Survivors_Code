using UnityEngine;

public class TargetBurstSkillInst : SkillInstance
{
    public TargetBurstSkillInst()
    {
        weaponSkill = new TargetBurst();
        skillType = SkillType.TargetBurst;
        skillName = weaponSkill.skillData.skillName;
        skillIcon = Managers.Resource.Load<Sprite>(weaponSkill.skillData.iconName);
        skillCategory = weaponSkill.skillData.skillCategory;
        maxLevel = weaponSkill.skillData.maxLevel;
        description = weaponSkill.skillData.description;
    }
    public override void Apply(PlayerController player)
    {
        if (level == 0)
        {
            player.AddAutoAttack(weaponSkill);
        }
        level++;
        weaponSkill.SetData(level);
        Managers.Data.PlayerDatas.skills[SkillType.TargetBurst] = level;
        
    }
    public override void UseSkill(PlayerController player) { }

    public override void InitSkill(PlayerController player, int level)
    {
        this.level = level;
        weaponSkill.SetData(level);
        player.AddAutoAttack(weaponSkill);
    }
}
