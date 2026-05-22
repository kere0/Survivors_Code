using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AbsorbComponent
{
    private PlayerController player;
    private List<BaseItem> absorbItemList = new List<BaseItem>();
    private Queue<float> expQueue = new Queue<float>();
    private bool isGainingExp = false;
    private float targetExp = 0;
    private bool isOverExp = false;
    private float remainExp = 0;
    private bool isRemainExp = false;
    public float absorbItemRange = 2f;
    public UtilitySkill skill;

    public AbsorbComponent(PlayerController player)
    {
        this.player = player;
    }
    public void SetAbsorbLevel(int level)
    {
        absorbItemRange = 2f + level;
    }
    public void Update()
    {
        AbsorbItems();
        RegisterAbsorbItems();
        GainExp();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.CurrentHp = Mathf.Clamp(player.CurrentHp + 100f, 0, player.MaxHp);
            player.OnHpChanged?.Invoke();
        }
    }
    private void GainExp()
    {
        if (Managers.Data.PlayerDatas.level >= Managers.Data.PlayerDatas.maxLevel)
        {
            return;
        }
        // 1. 새로운 경험치를 큐에서 꺼낼 때
        if (isGainingExp == false && expQueue.Count > 0)
        {
            isGainingExp = true;
            float addedExp = expQueue.Dequeue();
            float maxExp = 30f + player.PlayerData.level * 10f;
            
            // 현재 경험치 + 먹은 경험치
            float totalPredictedExp = player.PlayerData.currentExp + addedExp;
        
            if (totalPredictedExp >= maxExp)
            {
                remainExp = totalPredictedExp - maxExp; // 넘친 양 저장
                targetExp = maxExp;
                isOverExp = true;
            }
            else
            {
                targetExp = totalPredictedExp;
                remainExp = 0;
                isOverExp = false;
            }
        }
        
        if (isGainingExp)
        {
            // 2. 바가 차오르는 연출
            player.PlayerData.currentExp = Mathf.MoveTowards(player.PlayerData.currentExp, targetExp, Time.deltaTime * 500f);
            UI_HUD.Instance.SetExp();
        
            // 3. 목표 도달 확인
            if (Mathf.Approximately(player.PlayerData.currentExp, targetExp))
            {
                if (isOverExp == true)
                {
                    // [레벨업 즉시 실행]
                    ProcessLevelUp();
                    if (Managers.Data.PlayerDatas.level >= Managers.Data.PlayerDatas.maxLevel)
                    {
                        UI_HUD.Instance.SetExp();
                        return;
                    }
                    if (remainExp > 0)
                    {
                        // 다음 레벨의 maxExp를 다시 계산해서 remainExp가 또 레벨업 수준인지 체크
                        float nextMaxExp = 100f + player.PlayerData.level * 10f;
                        
                        UI_HUD.Instance.SetExp();
                        if (remainExp >= nextMaxExp)
                        {
                            targetExp = nextMaxExp;
                            remainExp -= nextMaxExp;
                            isOverExp = true;
                        }
                        else
                        {
                            targetExp = remainExp;
                            remainExp = 0;
                            isOverExp = false;
                        }
                        // isGainingExp를 true로 유지해서 다음 프레임에 0부터 다시 차오르게 함
                    }
                    else
                    {
                        isGainingExp = false;
                        targetExp = 0;
                    }
                }
                else
                {
                    isGainingExp = false;
                    targetExp = 0;
                }
            }
        }
    }       
    private void ProcessLevelUp()
    {
        if (PlayerController.Instance.isMaintenance != true)
        {
            Managers.Resource.Instantiate("LevelUpEffect", pooling: true).GetComponent<LevelUpEffect>().SetOwner(player);
        }
        player.PlayerData.currentExp = 0;
        player.PlayerData.level++;
        UI_HUD.Instance.SetLevelText();
        Managers.Data.PlayerDatas.skillPoint++;
        float addHp = 10f; 
        Managers.Data.PlayerDatas.maxHp += addHp;
        player.CurrentHp += addHp;
        player.OnHpChanged?.Invoke();
        Canvas_InGameUI.Instance.skillUI.UpdateSkillPointText();
    }
    public void TestLevelUp()
    {
        if (Managers.Data.PlayerDatas.level == Managers.Data.PlayerDatas.maxLevel || PlayerController.Instance.isInteracting == true) return;
        ProcessLevelUp();
        isGainingExp = false;
        targetExp = 0;
        remainExp = 0;
        isOverExp = false;
        UI_HUD.Instance.SetExp();
        Canvas_InGameUI.Instance.skillUI.UpdateSkillPointText();
    }
    private void AbsorbItems()
    {
        if (absorbItemList.Count > 0)
        {
            for (int i = absorbItemList.Count - 1; i >= 0; i--)
            {
                BaseItem item = absorbItemList[i];
                Vector3 dir = (player.GetAbsorb().position - item.transform.position).normalized;
                item.transform.position += dir * 13f * Time.deltaTime;
                if ((player.GetAbsorb().position - item.transform.position).sqrMagnitude < 0.01f)
                {
                    switch (item.itemInfo.itemCategory)
                    {
                        case ItemCategory.Gem:
                            if (Managers.Data.PlayerDatas.level == Managers.Data.PlayerDatas.maxLevel) break;
                            expQueue.Enqueue(30);
                            break;
                        case ItemCategory.Equipment:
                            AbsorbEquipment(item);
                            break;
                        case ItemCategory.EnhanceStone:
                            Managers.Data.PlayerDatas.enhanceStoneCount++;
                            Managers.Data.PlayerDatas.currentBattleAcquiredEnhanceStone++;
                            break;
                        case ItemCategory.HpItem:
                            player.CurrentHp = Mathf.Clamp(player.CurrentHp + 10f, 0, player.MaxHp);
                            player.OnHpChanged?.Invoke();
                            UI_HUD.Instance.healScreenEffect.gameObject.SetActive(true);
                            UI_HUD.Instance.healScreenEffect.StartEffect();
                            break;
                    }
                    Managers.Pool.ObjPush(item.gameObject);
                    absorbItemList.RemoveAt(i);
                    Canvas_InGameUI.Instance.inventoryUI.SetData();
                }
            }
        }
    }
    private void AbsorbEquipment(BaseItem item)
    {
        List<ItemInfo> itemList = Managers.Data.PlayerDatas.myItems;
        if (Managers.Data.PlayerDatas.currentSlotCheck.Count < itemList.Count)
        {
            for (int num = 0; num < Managers.Data.PlayerDatas.slotCount; num++)
            {
                if (itemList[num] == null)
                {
                    itemList[num] = item.itemInfo;
                    Managers.Data.PlayerDatas.currentBattleAcquiredItems.Add(item.itemInfo);
                    Managers.Data.PlayerDatas.currentSlotCheck.Add(itemList[num]);
                    break;
                }
            }
        }
        else
        {
            // 꽉차면 강화석으로 바꿈
            int value = 0;
            if (item.itemInfo.rarity == ItemRarity.Common)
            {
                value = 1;
            }
            else if (item.itemInfo.rarity == ItemRarity.Rare)
            {
                value = 2;
            }
            else if (item.itemInfo.rarity == ItemRarity.Legendary)
            {
                value = 3;
            }
            Managers.Data.PlayerDatas.enhanceStoneCount += value;
            Managers.Data.PlayerDatas.currentBattleAcquiredEnhanceStone += value;
            Debug.Log(Managers.Data.PlayerDatas.enhanceStoneCount + "강화석 개수");            
        }
    }
    private void RegisterAbsorbItems()
    {
        List<BaseItem> items = GridManager.Instance.GetNeighorItems(player.transform.position, absorbItemRange);
        foreach (BaseItem item in items)
        {
            float distSqr = (item.transform.position - player.transform.position).sqrMagnitude;
            if (distSqr <= absorbItemRange * absorbItemRange)
            {
                GridManager.Instance.DeleteItemGrid(item);
                absorbItemList.Add(item);
                if (item.itemInfo.itemCategory == ItemCategory.Equipment || item.itemInfo.itemCategory == ItemCategory.HpItem)
                {
                    item.StopEffect();
                }
            }
        }
    }
}
