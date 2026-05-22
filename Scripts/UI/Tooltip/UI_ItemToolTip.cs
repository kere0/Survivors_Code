using TMPro;
using UnityEngine;

public class UI_ItemToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI rarityText;
    [SerializeField] private TextMeshProUGUI valueText;
    private Color rareColor = new Color(0.33f, 0.47f, 1, 1);
    public void SetTooltip(ItemInfo itemInfo)
    {
        if (itemInfo.enhanceLevel == 0)
        {
            nameText.text = $"{itemInfo.itemName}";
        }
        else
        {
            nameText.text = $"{itemInfo.itemName} (+{itemInfo.enhanceLevel})";
        }

        if (itemInfo.rarity == ItemRarity.Common)
        {
            rarityText.color = Color.white;
            rarityText.text = "일반";
        }
        else if (itemInfo.rarity == ItemRarity.Rare)
        {
            rarityText.color = rareColor;
            rarityText.text = "희귀";
        }
        else if (itemInfo.rarity == ItemRarity.Legendary)
        {
            rarityText.color = Color.yellow;
            rarityText.text = "전설";
        }

        if (itemInfo.itemType == ItemType.Suit)
        {
            valueText.text = $"방어력 : {itemInfo.value}";
        }
        else if (itemInfo.itemType == ItemType.Boots)
        {
            valueText.text = $"이동속도 : {itemInfo.value}";
        }
        else if (itemInfo.itemType == ItemType.Gun)
        {
            valueText.text = $"공격력 : {itemInfo.value}";
        }
    }
}
