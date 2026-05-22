using UnityEngine;

public class MagnetSkillInst : SkillInstance
{
    public MagnetSkillInst()
    {
        utilitySkill = new Magnet();
        skillType = SkillType.Magnet;
        skillName = utilitySkill.skillData.skillName;
        skillIcon = Managers.Resource.Load<Sprite>(utilitySkill.skillData.iconName);
        skillCategory = utilitySkill.skillData.skillCategory;
        maxLevel = utilitySkill.skillData.maxLevel;
        description = utilitySkill.skillData.description;
    }
    public override void Apply(PlayerController player)
    {
        level++;
        player.SetAbsorb(level);
        Managers.Data.PlayerDatas.skills[SkillType.Magnet] = level;
    }
    public override void UseSkill(PlayerController player) { }
    public override void InitSkill(PlayerController player, int level)
    {
        this.level = level;
        player.SetAbsorb(level);
    }
}
