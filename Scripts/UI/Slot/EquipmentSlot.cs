using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlot : BaseSlot
{
    public ItemType slotItemType;
    private void Start()
    {
        slotType = SlotType.Item;
    }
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
            SetPlayerInfo(item);
            UI_Equipment.Instance.SetPlayerInfo(slotItemType);
            return true;
        }
        if (item.itemType != slotItemType) return false;
        slotItem = item;
        iconImage.gameObject.SetActive(true);
        outlineImage.gameObject.SetActive(true);
        itemEnhanceCountText.gameObject.SetActive(true);
        iconImage.sprite = slotItem.icon;
        outlineImage.color = slotItem.rarityColor;
        if (slotItem.enhanceLevel != 0)
        {
            itemEnhanceCountText.gameObject.SetActive(true);
            itemEnhanceCountText.text = $"+{item.enhanceLevel}";
        }
        else
        {
            itemEnhanceCountText.gameObject.SetActive(false);
        }
        SetPlayerInfo(item);
        UI_Equipment.Instance.SetPlayerInfo(slotItemType);
        return true;
    }
    private void SetPlayerInfo(ItemInfo item)
    {
        switch (slotItemType)
        {
            case ItemType.Suit:
                Managers.Data.PlayerDatas.EquipedItem.suit = item;
                break;
            case ItemType.Boots:
                Managers.Data.PlayerDatas.EquipedItem.boots = item;
                break;
            case  ItemType.Gun:
                Managers.Data.PlayerDatas.EquipedItem.gun = item;
                break;
        }
    }
}
