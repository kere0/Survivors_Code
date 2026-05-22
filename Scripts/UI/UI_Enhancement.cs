using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UI_Enhancement : MonoBehaviour
{
    [SerializeField] private EnhancementSlot enhancementSlot;
    [SerializeField] private Button  enhancementButton;
    private void Awake()
    {
        enhancementButton.onClick.AddListener(EnhancementButtonClick);
    }

    private void OnDisable()
    {
        if (enhancementSlot.slotItem != null)
        {
            List<ItemInfo> itemList = Managers.Data.PlayerDatas.myItems;
            for (int num = 0; num < Managers.Data.PlayerDatas.slotCount; num++)
            {
                if (itemList[num] == null)
                {
                    itemList[num] = enhancementSlot.slotItem;
                    enhancementSlot.SetSlot(null);
                    break;
                }
            }
        }
    }
    private void EnhancementButtonClick()
    {
        if (enhancementSlot.slotItem == null) return;
        enhancementSlot.ItemEnhancemnet();
    }
}
