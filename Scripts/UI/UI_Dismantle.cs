using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Dismantle : MonoBehaviour
{
    [SerializeField] private DismantleSlot dismantleSlot;
    [SerializeField] private UI_Inventory inventoryUI;
    [SerializeField] private Button  dismantleButton;
    [SerializeField] private Toggle commonToggle;
    [SerializeField] private Toggle rarityToggle;
    [SerializeField] private Toggle legendaryToggle;
    public TextMeshProUGUI acquiredEnhancementStoneText;
    public int acquiredEnhancementStoneValue = 3;
    [SerializeField] private ParticleSystem dismantleEffect;
    private void Awake()
    {
        dismantleButton.onClick.AddListener(DismantleButtonClick);
    }

    private void OnDisable()
    {
        if (dismantleSlot.slotItem != null)
        {
            List<ItemInfo> itemList = Managers.Data.PlayerDatas.myItems;
            for (int num = 0; num < Managers.Data.PlayerDatas.slotCount; num++)
            {
                if (itemList[num] == null)
                {
                    itemList[num] = dismantleSlot.slotItem;
                    dismantleSlot.SetSlot(null);
                    inventoryUI.SetData();
                    break;
                }
            }
        }
        RemoveToggle();
        dismantleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void Start()
    {
        commonToggle.onValueChanged.AddListener(OnCommonToggleClick);
        rarityToggle.onValueChanged.AddListener(OnRarityToggleClick);
        legendaryToggle.onValueChanged.AddListener(OnLegendaryToggleClick);

    }
    public void RemoveToggle()
    {
        commonToggle.isOn = false;
        rarityToggle.isOn = false;
        legendaryToggle.isOn = false;
        acquiredEnhancementStoneText.text = $"획득 강화석 : 0";
    }
    private void DismantleButtonClick()
    {
        if(dismantleSlot.slotItem == null && commonToggle.isOn == false && rarityToggle.isOn == false && legendaryToggle.isOn == false) return;
        if (dismantleSlot.slotItem != null)
        {
            dismantleSlot.ItemDismantle();
            Managers.Data.PlayerDatas.enhanceStoneCount += acquiredEnhancementStoneValue;
        }
        else
        {
            // 일관 분해
            List<ItemInfo> myItems = Managers.Data.PlayerDatas.myItems;
            int count = 0;
            for (int i = myItems.Count - 1; i >= 0; i--)
            {
                if (myItems[i] == null) continue;

                bool shouldDismantle = 
                    (commonToggle.isOn && myItems[i].rarity == ItemRarity.Common) ||
                    (rarityToggle.isOn && myItems[i].rarity == ItemRarity.Rare) ||
                    (legendaryToggle.isOn && myItems[i].rarity == ItemRarity.Legendary);

                if (shouldDismantle == true)
                {
                    Managers.Data.PlayerDatas.enhanceStoneCount += acquiredEnhancementStoneValue;
                    Managers.Data.PlayerDatas.currentSlotCheck.Remove(myItems[i]);
                    count++;
                    myItems[i] = null;
                }
            }
            if (count == 0) return;
            dismantleSlot.SetSlot(null);
        }
        dismantleEffect.gameObject.SetActive(true);
        dismantleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        dismantleEffect.Play(true);
        inventoryUI.EnhanceStoneUpdate();
        inventoryUI.SetData();
        RemoveToggle();
        acquiredEnhancementStoneText.text = $"획득 강화석 : 0";
    }
    private void OnCommonToggleClick(bool value)
    {
        UpdateExpectedResult();
    }
    private void OnRarityToggleClick(bool value)
    {
        UpdateExpectedResult();
    }
    private void OnLegendaryToggleClick(bool value)
    {
        UpdateExpectedResult();
    }
    private void UpdateExpectedResult()
    {
        int totalCount = 0;
         // 1. 단일 슬롯에 올라가 있는 아이템 체크
         if (dismantleSlot.slotItem != null)
         {
             List<ItemInfo> itemList = Managers.Data.PlayerDatas.myItems;
             for (int num = 0; num < Managers.Data.PlayerDatas.slotCount; num++)
             {
                 if (itemList[num] == null)
                 {
                     itemList[num] = dismantleSlot.slotItem;
                     dismantleSlot.SetSlot(null);
                     inventoryUI.SetData();
                     break;
                 }
             }
         }
        // 2. 인벤토리 내의 아이템들 체크 (토글 조건에 맞는 것만)
        foreach (var item in Managers.Data.PlayerDatas.myItems)
        {
            if (item == null) continue;

            bool isTarget = (commonToggle.isOn && item.rarity == ItemRarity.Common) ||
                            (rarityToggle.isOn && item.rarity == ItemRarity.Rare) ||
                            (legendaryToggle.isOn && item.rarity == ItemRarity.Legendary);

            if (isTarget == true)
            {
                totalCount++;
            }
        }
        // UI 업데이트
        acquiredEnhancementStoneText.text = $"획득 강화석 : {totalCount * acquiredEnhancementStoneValue}";
    }
}
