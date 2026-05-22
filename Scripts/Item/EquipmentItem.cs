using UnityEngine;

public class EquipmentItem : BaseItem
{
    public GameObject commonEffect;
    public GameObject rareEffect;
    public GameObject legendaryEffect;
    public void Init(ItemInfo info, Vector3 pos)
    {
        itemInfo = info;
        sprite.color = itemInfo.rarityColor;
        transform.position = pos;
        switch (itemInfo.rarity)
        {
            case ItemRarity.Common:
                commonEffect.SetActive(true);
                break;
            case ItemRarity.Rare:
                rareEffect.SetActive(true);
                break;
            case ItemRarity.Legendary:
                legendaryEffect.SetActive(true);
                break;
        }
    }
    public override void StopEffect()
    {
        commonEffect.SetActive(false);
        rareEffect.SetActive(false);
        legendaryEffect.SetActive(false);
    }
}
