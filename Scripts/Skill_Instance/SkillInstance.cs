using UnityEngine;


public abstract class SkillInstance : ISlotContent
{
    public WeaponSkill weaponSkill;
    public Magnet utilitySkill;
    public SkillType skillType;

    public int level = 0;
    public int maxLevel = 0;
    public Sprite skillIcon;
    public string skillName;
    public SkillCategory skillCategory;
    public string description;
    
    public abstract void Apply(PlayerController player);
    public abstract void UseSkill(PlayerController player);
    public abstract void InitSkill(PlayerController player, int level);
    public SlotType SlotType { get; }
}
