using UnityEngine;

public class ItemDropManager : MonoBehaviour
{
    [SerializeField] private ItemDropSO itemDropSo;
    [SerializeField] private ItemSizeSO itemSizeSo;

    private ItemRarity GetRandomItemRarity()
    {
        ItemDropSO.RarityProbability[] rarities = itemDropSo.rarityProbabilities;
        float total = 0;
        foreach (ItemDropSO.RarityProbability grade in rarities)
        {
            total += grade.probability;
        }
        float random = Random.Range(0, total);
        float cumulative = 0;
        foreach (ItemDropSO.RarityProbability grade in rarities)
        {
            cumulative += grade.probability;
            if (random < cumulative)
            {
                return grade.rarity;
            }
        }
        return rarities[0].rarity;
    }

    public ItemInfo GetRandomItem()
    {
        ItemType rand = (ItemType)Random.Range(0, 3);
        ItemRarity itemRarity = GetRandomItemRarity();
        ItemData itemdata = Managers.Data.ItemInfos[rand][itemRarity];
        Color color = Color.clear;
        switch (itemRarity)
        {
            case ItemRarity.Common:
                color = Color.white;
                break;
            case ItemRarity.Rare:
                color = Color.blue;
                break;
            case ItemRarity.Legendary:
                color = Color.yellow;
                break;
        }
        int randValue = Random.Range(itemdata.MinValue, itemdata.MaxValue + 1);
        ItemInfo itemInfo = new ItemInfo
        {
            itemName = itemdata.ItemName,
            rarity = itemRarity,
            itemType = rand,
            itemCategory = ItemCategory.Equipment,
            prefabName = itemdata.PrefabName,
            icon = Managers.Resource.Load<Sprite>(itemdata.Icon),
            value = randValue,
            rarityColor = color
        };
        return itemInfo;
    }
    public ItemInfo GetLegendaryItem()
    {
        ItemType rand = (ItemType)Random.Range(0, 3);
        ItemRarity itemRarity = ItemRarity.Legendary;
        ItemData itemdata = Managers.Data.ItemInfos[rand][itemRarity];
        Color color = Color.clear;
        switch (itemRarity)
        {
            case ItemRarity.Common:
                color = Color.white;
                break;
            case ItemRarity.Rare:
                color = Color.blue;
                break;
            case ItemRarity.Legendary:
                color = Color.yellow;
                break;
        }
        int randValue = Random.Range(itemdata.MinValue, itemdata.MaxValue + 1);
        ItemInfo itemInfo = new ItemInfo
        {
            itemName = itemdata.ItemName,
            rarity = itemRarity,
            itemType = rand,
            itemCategory = ItemCategory.Equipment,
            prefabName = itemdata.PrefabName,
            icon = Managers.Resource.Load<Sprite>(itemdata.Icon),
            value = randValue,
            rarityColor = color
        };
        return itemInfo;
    }
}
