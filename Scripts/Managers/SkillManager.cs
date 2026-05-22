using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum SkillType
{
    DefaultGun,
    ShotGun,
    FlameGun,
    PlasmaGun,
    TargetBurst,
    Magnet
}
public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance;
    public PlayerController player;
    public List<SkillInstance> skills;
    [SerializeField] private UI_QuickSlotManager quickSlotManager;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        InitSkills();
        player = PlayerController.Instance;
    }
    private void InitSkills()
    {
        skills = new List<SkillInstance>
        {
            new DefaultGunSkillInst(),
            new ShotGunSkillInst(),
            new FlameGunSkillInst(),
            new PlasmaGunSkillInst(),
            new TargetBurstSkillInst(),
            new MagnetSkillInst()
        };
        // 데이터가 있으면 값 넣어주기
        SetData();
        if (quickSlotManager != null)
        {
            quickSlotManager.InitQuickSlots();
        }
    }
    private void SetData()
    {
        foreach (var skill in Managers.Data.PlayerDatas.skills)
        {
            SkillInstance skillInstance = skills[(int)skill.Key];
            skillInstance.InitSkill(player, skill.Value);
        }
    }
}
