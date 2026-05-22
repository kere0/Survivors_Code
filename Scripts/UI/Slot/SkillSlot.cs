using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot : BaseSlot
{
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillLevel;
    [SerializeField] private TextMeshProUGUI maxText;
    [SerializeField] private Button skillUpButton;
    public event Action<int, SkillInstance> OnSkillUp;

    private void Awake()
    {
        skillUpButton.onClick.AddListener(SkillUpClicked);
    }
    private void Start()
    {
        slotType = SlotType.Skill;
        skillName.text = skillInstance.skillName;
    }
    void OnEnable()
    {
        SetUIInfo();
    }
    public void SetUIInfo()
    {
        if (skillInstance == null) return;
        skillLevel.text = skillInstance.level.ToString();
        skillLevel.text = $"{skillInstance.level} / {skillInstance.maxLevel}";
        iconImage.sprite = skillInstance.skillIcon;
        if (skillInstance.level == skillInstance.maxLevel)
        {
            skillUpButton.gameObject.SetActive(false);
            maxText.gameObject.SetActive(true);
        }
    }
    public void SkillUpClicked()
    {
        if (Managers.Data.PlayerDatas.skillPoint < 1) return;
        if(skillInstance.maxLevel <= skillInstance.level) return;
        Managers.Data.PlayerDatas.skillPoint--;
        OnSkillUp?.Invoke(slotNumber, skillInstance);
        if (skillInstance.level == skillInstance.maxLevel)
        {
            skillUpButton.gameObject.SetActive(false);
            maxText.gameObject.SetActive(true);
        }
    }
}
