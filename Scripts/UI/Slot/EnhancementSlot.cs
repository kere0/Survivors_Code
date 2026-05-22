using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnhancementSlot : BaseSlot
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI enhancementCountText;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private TextMeshProUGUI probabilityText;
    [SerializeField] private TextMeshProUGUI enhanceStoneText;
    [SerializeField] private GameObject enhanceInfo;
    [SerializeField] private ParticleSystem successEffect;
    [SerializeField] private ParticleSystem failEffect;
    private int suitEnhancementValue = 3;
    private int bootsEnhancementValue = 1;
    private int gunEnhancementValue = 3;
    private int requiredStoneValue;
    private void Start()
    {
        slotType = SlotType.Item;
        SetSlot(null); }
    public override bool SetSlot(ISlotContent slotContent)
    {
        ItemInfo item = slotContent as ItemInfo;
        if (item == null)
        {
            slotItem = null;
            iconImage.gameObject.SetActive(false);
            outlineImage.gameObject.SetActive(false);
            itemEnhanceCountText.gameObject.SetActive(false);
            iconImage.sprite = null;
            enhanceInfo.SetActive(false);
            return true;
        }
        if (item.itemCategory == ItemCategory.Equipment)
        {
            slotItem = item;
            iconImage.gameObject.SetActive(true);
            outlineImage.gameObject.SetActive(true);
            iconImage.sprite = slotItem.icon;
            outlineImage.color = slotItem.rarityColor;
            requiredStoneValue = 10 + slotItem.enhanceLevel * 5;
            SetTextUI();
        }
        return true;
    }
    public void ItemEnhancemnet()
    {
        int random = Random.Range(0, 100);
        if (random >= 100 - slotItem.enhanceLevel * 10)
        {
            successEffect.gameObject.SetActive(false);
            failEffect.gameObject.SetActive(true);
            failEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            failEffect.Play(true);
            return;
        }
        if (Managers.Data.PlayerDatas.enhanceStoneCount < requiredStoneValue) return;
        failEffect.gameObject.SetActive(false);
        successEffect.gameObject.SetActive(true);
        successEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        successEffect.Play(true);
        switch (slotItem.itemType)
        {
            case ItemType.Suit:
                slotItem.value += suitEnhancementValue;
                break;
            case ItemType.Boots:
                slotItem.value += bootsEnhancementValue;
                break;
            case ItemType.Gun:
                slotItem.value += gunEnhancementValue;
                break;
        }
        Managers.Data.PlayerDatas.enhanceStoneCount -= requiredStoneValue;
        Canvas_InGameUI.Instance.inventoryUI.EnhanceStoneUpdate();
        slotItem.enhanceLevel++;
        SetTextUI();
    }
    private void SetTextUI()
    {
        int nextEnhanceLevel = slotItem.enhanceLevel + 1;
        int nextValue;
        if (slotItem.enhanceLevel != 0)
        {
            itemNameText.text = $"{slotItem.itemName} (+{slotItem.enhanceLevel})";
        }
        else
        {
            itemNameText.text = $"{slotItem.itemName}";
        }
        enhanceInfo.SetActive(true);
            
        switch (slotItem.itemType)
        {
            case ItemType.Suit:
                nextValue = slotItem.value + suitEnhancementValue;
                valueText.text = $"방어력 {slotItem.value} -> {nextValue} (+{nextValue - slotItem.value})";
                break;
            case ItemType.Boots:
                nextValue = slotItem.value + bootsEnhancementValue;
                valueText.text = $"이동속도 {slotItem.value} -> {nextValue} (+{nextValue - slotItem.value})";
                break;
            case ItemType.Gun:
                nextValue = slotItem.value + gunEnhancementValue;
                valueText.text = $"공격력 {slotItem.value} -> {nextValue} (+{nextValue - slotItem.value})";
                break;
        }
        enhancementCountText.text = $"{slotItem.enhanceLevel}강 -> {nextEnhanceLevel}강";
        probabilityText.text = $"성공 확률 : {100 - slotItem.enhanceLevel * 10}%";
        enhanceStoneText.text = $"필요 강화석 : {requiredStoneValue}";
            
        if (slotItem.enhanceLevel != 0)
        {
            itemEnhanceCountText.gameObject.SetActive(true);
            itemEnhanceCountText.text = $"+{slotItem.enhanceLevel}";
        }
        else
        {
            itemEnhanceCountText.gameObject.SetActive(false);
            itemEnhanceCountText.text = $"";
        }
    }
}
