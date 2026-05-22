using UnityEngine;

public class Magnet : UtilitySkill
{
    private float range;
    public Magnet()
    {
        skillData = Managers.Resource.Load<UtilitySkillData>("Magnet");
    }
}
