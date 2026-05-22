using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuickSlot : BaseSlot
{
    [SerializeField] private GameObject maskImage;
    [SerializeField] private Image cooldownImage;
    [SerializeField] private TextMeshProUGUI cooldownText;
    public GameObject useSkillFrame;
    private bool isShowingCooldown = false;
    public TextMeshProUGUI quickSlotNumText;
    public event Action<int> OnEquipSkill;

    private void Start()
    {
        slotType = SlotType.Quick;
    }
    public override bool SetSlot(ISlotContent slotContent)
    {
        SkillInstance skill = slotContent as SkillInstance;
        if (skill == null)
        {
            skillInstance = null;
            maskImage.gameObject.SetActive(false);
            iconImage.gameObject.SetActive(false);
            iconImage.sprite = null;
            Managers.Data.PlayerDatas.quickSlots[slotNumber] = null;
            return true;
        } 
        skillInstance = skill;
        maskImage.gameObject.SetActive(true);
        iconImage.gameObject.SetActive(true);
        iconImage.sprite = skillInstance.skillIcon;
        OnEquipSkill?.Invoke(slotNumber);
        Managers.Data.PlayerDatas.quickSlots[slotNumber] = skill;
        return true;
    }
    public void UpdateCooldown(float progress, float currentSeconds)
    {
        if (cooldownImage == null) return;
        
        // progress가 1이면 쿨타임 끝, 0이면 쿨타임 시작 직후
        cooldownImage.fillAmount = progress;
        
        if (progress <= 0)
        {
            if (isShowingCooldown == true)
            {
                isShowingCooldown = false;
                cooldownImage.gameObject.SetActive(false);
                cooldownText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (isShowingCooldown == false)
            {
                isShowingCooldown = true;
                cooldownImage.gameObject.SetActive(true);
                cooldownText.gameObject.SetActive(true);
                
            }
            cooldownText.text = Mathf.CeilToInt(currentSeconds).ToString();
        }
    }
}
