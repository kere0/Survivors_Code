using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public PlayerData()
    {
        myItems = new List<ItemInfo>(slotCount);
        for (int i = 0; i < slotCount; i++)
        {
            myItems.Add(null);
        }
    }
    public List<ItemInfo> myItems;
    // BattleData
    public bool isWin;
    public float aliveTime;
    public List<ItemInfo> currentBattleAcquiredItems = new List<ItemInfo>();
    public int currentBattleAcquiredEnhanceStone;
    public int totalKillMonsterCount;
    public float totalDamage;
    
    public EquipedItem EquipedItem =  new EquipedItem();
    public int enhanceStoneCount = 0;
    public int slotCount = 25;
    public HashSet<ItemInfo> currentSlotCheck = new HashSet<ItemInfo>();
    public int level = 1;
    public int maxLevel = 50;
    public float currentExp = 0;
    public float maxHp = 200;
    public bool hasReceivedStartingSet = false;
    public bool completedSetItemQuest = false;
    public bool isFirstGameStart = false;
    public bool isPortalOpen = false;
    public Dictionary<SkillType, int> skills = new Dictionary<SkillType, int>();
    public Dictionary<int, SkillInstance> quickSlots = new Dictionary<int, SkillInstance>();
    public int currentQuickslotNum = -1;
    public int skillPoint = 0;
    public int clearStageCount = 0;
    public int maxStage = 5;
    
    // StageData
    public StageData currentStageData = new StageData();
    //public string selectStageName;

    public void BattleDataClear()
    {
        aliveTime = 0;
        Managers.Data.PlayerDatas.currentBattleAcquiredItems.Clear();
        Managers.Data.PlayerDatas.currentBattleAcquiredEnhanceStone = 0;
        totalKillMonsterCount = 0;
        totalDamage = 0;
    }
}