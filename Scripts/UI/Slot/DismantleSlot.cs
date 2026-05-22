using TMPro;
using UnityEngine;

public class DismantleSlot : BaseSlot
{
    private ItemRarity itemRarity;
    [SerializeField] private TextMeshProUGUI itemNameText;

    private void Start()
    {
        slotType = SlotType.Item;
        SetSlot(null);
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
            itemNameText.gameObject.SetActive(false);
            iconImage.sprite = null;
            UI_Forge.Instance.dismantleUI.acquiredEnhancementStoneText.text = $"획득 강화석 : 0";

            return true;
        }
        if (item.itemCategory == ItemCategory.Equipment)
        {
            // toggle이 눌럿져 잇다면
            UI_Forge.Instance.dismantleUI.RemoveToggle();
            slotItem = item;
            iconImage.gameObject.SetActive(true);
            outlineImage.gameObject.SetActive(true);
            iconImage.sprite = slotItem.icon;
            outlineImage.color = slotItem.rarityColor;
            if (slotItem.enhanceLevel != 0)
            {
                itemEnhanceCountText.gameObject.SetActive(true);
                itemEnhanceCountText.text = $"+{item.enhanceLevel}";
                itemNameText.text = $"{slotItem.itemName} (+{slotItem.enhanceLevel})";
            }
            else
            {
                itemNameText.gameObject.SetActive(true);
                itemNameText.text = $"{slotItem.itemName}";
            }
            UI_Forge.Instance.dismantleUI.acquiredEnhancementStoneText.text = $"획득 강화석 : {UI_Forge.Instance.dismantleUI.acquiredEnhancementStoneValue}";
        }
        return true;
    }
    public void ItemDismantle()
    {
        SetSlot(null);
    }
}
