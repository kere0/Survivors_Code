using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [SerializeField] private ItemDropManager itemDropManager;
    public void EquipmentItemGenerate(BaseMonster monster)
    {
        ItemInfo itemInfo = itemDropManager.GetRandomItem();

        EquipmentItem equipmentItem = Managers.Resource.Instantiate(itemInfo.prefabName, pooling: true).GetComponent<EquipmentItem>();
        Vector3 pos = monster.transform.position;
        pos.y = equipmentItem.defaultPos;
        equipmentItem.Init(itemInfo, pos);
        GridManager.Instance.SetItemGrid(equipmentItem);
    }

    public void EquipmentLegendaryItemGenerate(BaseMonster monster)
    {
        ItemInfo itemInfo = itemDropManager.GetLegendaryItem();
        EquipmentItem equipmentItem = Managers.Resource.Instantiate(itemInfo.prefabName, pooling: true).GetComponent<EquipmentItem>();
        Vector3 pos = monster.transform.position;
        pos.y = equipmentItem.defaultPos;
        equipmentItem.Init(itemInfo, pos);
        GridManager.Instance.SetItemGrid(equipmentItem);
    }
    public void GemGenerate(BaseMonster monster)
    {
        GameObject gem = Managers.Resource.Instantiate("GemPrefab", pooling: true);
        BaseItem baseItem = gem.GetComponent<BaseItem>();
        gem.transform.position = monster.transform.position;
        ItemInfo itemInfo = new ItemInfo
        {
            itemType = ItemType.Gem,
            itemCategory = ItemCategory.Gem
        };
        baseItem.itemInfo = itemInfo;
        GridManager.Instance.SetItemGrid(baseItem);
    }

    public void EnhanceStoneGenerate(BaseMonster monster)
    {
        int rand = Random.Range(0, 100);
        if (rand < 70) return;
        GameObject enhanceStone = Managers.Resource.Instantiate("EnhanceStonePrefab", pooling: true);
        BaseItem baseItem = enhanceStone.GetComponent<BaseItem>();
        enhanceStone.transform.position = monster.transform.position + new Vector3(0.23f, 0, 0);
        ItemInfo itemInfo = new ItemInfo
        {
            itemType = ItemType.EnhanceStone,
            itemCategory = ItemCategory.EnhanceStone
        };
        baseItem.itemInfo = itemInfo;
        GridManager.Instance.SetItemGrid(baseItem);
    }
    public bool HPItemGenerate(BaseMonster monster)
    {
        int rand = Random.Range(0, 100);
        if (rand < 95) return false;
        GameObject hpItem = Managers.Resource.Instantiate("HpItemPrefab", pooling: true);
        BaseItem baseItem = hpItem.GetComponent<BaseItem>();
        hpItem.transform.position = monster.transform.position;
        ItemInfo itemInfo = new ItemInfo
        {
            itemType = ItemType.HpItem,
            itemCategory = ItemCategory.HpItem,
            value = 20
        };
        baseItem.itemInfo = itemInfo;
        GridManager.Instance.SetItemGrid(baseItem);
        return true;
    }
}
