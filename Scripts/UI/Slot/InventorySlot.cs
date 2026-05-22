using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : BaseSlot
{
    private void Start()
    {
        slotType = SlotType.Item;
    }
    public override bool SetSlot(ISlotContent slotContent)
    {
        ItemInfo item = slotContent as ItemInfo;
        if (item == null)
        {
            Managers.Data.PlayerDatas.currentSlotCheck.Remove(slotItem);
            slotItem = null;
            iconImage.gameObject.SetActive(false);
            outlineImage.gameObject.SetActive(false);
            itemEnhanceCountText.gameObject.SetActive(false);
            iconImage.sprite = null;
            itemEnhanceCountText.text = "";
            Managers.Data.PlayerDatas.myItems[slotNumber] = null;
            return true;
        }
        if (item.itemCategory == ItemCategory.Equipment)
        {
            slotItem = item;
            Managers.Data.PlayerDatas.currentSlotCheck.Add(slotItem);
            iconImage.gameObject.SetActive(true);
            outlineImage.gameObject.SetActive(true);
            iconImage.sprite = slotItem.icon;
            outlineImage.color = slotItem.rarityColor;
            if (slotItem.enhanceLevel != 0)
            {
                itemEnhanceCountText.gameObject.SetActive(true);
            }
            else
            {
                itemEnhanceCountText.gameObject.SetActive(false);
            }
            itemEnhanceCountText.text = $"+{item.enhanceLevel}";
            Managers.Data.PlayerDatas.myItems[slotNumber] = slotItem;
        }
        return true;
    }
}
