using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Skill : MonoBehaviour
{
    private bool isSkillSlotInit = false;
    private Transform slotsParent;
    [SerializeField] private Button closeButton;
    private List<SkillSlot> skillSlots = new List<SkillSlot>();
    [SerializeField] private TextMeshProUGUI skillPointText;
    [SerializeField] private GameObject skillPointNotice;
    private PlayerController player;
    private void Awake()
    {
        closeButton.onClick.AddListener(CloseButtonClick);
        slotsParent = transform.GetChild(0);
    }
    private void OnEnable()
    {
        if (isSkillSlotInit == false)
        {
            SkillSlotInit();
            isSkillSlotInit = true;
        }
        skillPointText.text = $"스킬 포인트 : {Managers.Data.PlayerDatas.skillPoint}";
    }

    private void Start()
    {
        player = PlayerController.Instance;
    }

    private void SkillSlotInit()
    {
        for (int i = 0; i < SkillManager.Instance.skills.Count; i++)
        {
            GameObject go = Managers.Resource.Instantiate("SkillSlot", slotsParent);
            SkillSlot skillSlot = go.GetComponent<SkillSlot>();
            skillSlot.skillInstance = SkillManager.Instance.skills[i];
            skillSlot.slotNumber = i;
            skillSlot.OnSkillUp -= LevelUpSkill;
            skillSlot.OnSkillUp += LevelUpSkill;
            skillSlot.SetUIInfo();
            skillSlots.Add(skillSlot);
        }
    }
    private void LevelUpSkill(int slotNumber, SkillInstance skillInstance)
    {
        skillInstance.Apply(player);
        Managers.Data.PlayerDatas.skills[skillInstance.skillType] = skillInstance.level;
        skillSlots[slotNumber].SetUIInfo();
        UpdateSkillPointText();
        TooltipManager.Instance.ShowSkillTooltip(skillInstance);
    }
    public void UpdateSkillPointText()
    {
        skillPointText.text = $"스킬 포인트 : {Managers.Data.PlayerDatas.skillPoint}";
        if (Managers.Data.PlayerDatas.skillPoint != 0)
        {
            skillPointNotice.SetActive(true);
        }
        else
        {
            skillPointNotice.SetActive(false);
        }
    }
    private void CloseButtonClick()
    {
        Time.timeScale = 1f;
        PlayerController.Instance.isMaintenance = false;
        gameObject.SetActive(false);
    }

}
