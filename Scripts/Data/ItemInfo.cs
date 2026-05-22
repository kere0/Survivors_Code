using UnityEngine;

public enum ItemRarity
{
    Common,
    Rare,
    Legendary
}

public enum ItemType
{
    Suit,
    Boots,
    Gun,
    Gem,
    EnhanceStone,
    HpItem
}

public enum ItemCategory
{
    None,
    Equipment,
    Gem,
    EnhanceStone,
    HpItem
}
public class ItemInfo : ISlotContent
{
    public string itemName;
    public ItemRarity rarity;
    public ItemType itemType;
    public ItemCategory itemCategory;
    public int enhanceLevel = 0;
    public string prefabName;
    public Sprite icon;
    public int value;
    public Color rarityColor;
}
public interface InterfaceID
{
    public int ID { get; }
}
public class ItemData : InterfaceID
{
    public int Id;
    public string ItemName;
    public string PrefabName;
    public ItemRarity Rarity;
    public ItemType ItemType;
    public string Icon;
    public int MinValue;
    public int MaxValue;
    public int ID => Id;
}
