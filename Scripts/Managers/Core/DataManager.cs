using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipedItem
{
    public ItemInfo suit;
    public ItemInfo boots;
    public ItemInfo gun;
}

public class DataManager
{
    public Dictionary<ItemType, Dictionary<ItemRarity, ItemData>> ItemInfos = new();
    public PlayerData PlayerDatas = new PlayerData();
    public Dictionary<int, DialogueData> DialogueDatas = new();
    public Dictionary<int, MonsterData> MonsterDatas = new();
    public Dictionary<int, StageData> StageDatas = new();
    public void StartSetResourceData()
    {
        LoadTextAssetResource();
        LoadSOResource();
        LoadAudioClipResource();
        LoadSpriteResource();
        Managers.Data.SetBattleResourceData();
        LoadPrefabResource();
    }
    public void SetBattleResourceData()
    {
        LoadMonsterPrefabResource();
        LoadBulletPrefabResource();
    }
    private void LoadMonsterPrefabResource()
    {
        Managers.Resource.LoadAllAsync<GameObject>("MonsterPrefab", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isMonsterDataLoaded = true;
                GameManager.Instance.LoadedBattleData();
                Debug.Log("프리팹리소스 로드 완료");
            }
        });
    }
    private void LoadBulletPrefabResource()
    {
        Managers.Resource.LoadAllAsync<GameObject>("BulletPrefab", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isBulletDataLoaded = true;
                GameManager.Instance.LoadedBattleData();
                Debug.Log("프리팹리소스 로드 완료");
            }
        });
    }
    private void LoadPrefabResource()
    {
        Managers.Resource.LoadAllAsync<GameObject>("Prefab", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isLoadedPrefab = true;
                GameManager.Instance.LoadedStartData();
                Debug.Log("프리팹리소스 로드 완료");
            }
        });
    }
    private void LoadSpriteResource()
    {
        Managers.Resource.LoadAllAsync<Sprite>("Sprite", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isLoadedSprite = true;
                GameManager.Instance.LoadedStartData();
                Debug.Log("Sprite 로드 완료");
            }
        });
    }
    private void LoadSOResource()
    {
        Managers.Resource.LoadAllAsync<ScriptableObject>("SO", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isLoadedSO = true;
                GameManager.Instance.LoadedStartData();
                Debug.Log("SO 로드 완료");
            }
        });
    }
    private void LoadTextAssetResource()
    {
        Managers.Resource.LoadAllAsync<TextAsset>("TextAsset", (key, count, totalCount) => 
        { 
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                Debug.Log("TextAsset 로드 완료");
                ItemDataCSVLoad();
                DialogueDataCSVLoad();
                MonsterDataCSVLoad();
                StageDataCSVLoad();
                GameManager.Instance.isLoadedData = true;
                GameManager.Instance.LoadedStartData();
            }
        });
    }
    private void LoadAudioClipResource()
    {
        Managers.Resource.LoadAllAsync<AudioClip>("AudioClip", (key, count, totalCount) => 
        {
            Debug.Log($"{key}, {count}, {totalCount}");
            if (count == totalCount)
            {
                GameManager.Instance.isAudioClip = true;
                GameManager.Instance.LoadedStartData();
                Debug.Log("AudioClip 로드 완료");
            }
        });
    }
    private void ItemDataCSVLoad()
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>("ItemData");

        Dictionary<int, ItemData> dict = Managers.CSVLoader.LoadCSV<ItemData>(textAsset);
        foreach (ItemData itemData in dict.Values)
        {
            if (ItemInfos.ContainsKey(itemData.ItemType) == false)
            {
                ItemInfos[itemData.ItemType] = new Dictionary<ItemRarity, ItemData>();
            }
            ItemInfos[itemData.ItemType][itemData.Rarity] = itemData;
        }
        
        Debug.Log("ItemData 로드 완료");

    }
    private void DialogueDataCSVLoad()
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>("DialogueData"); // CSV 파일명
        DialogueDatas = Managers.CSVLoader.LoadCSV<DialogueData>(textAsset);
       
        Debug.Log("DialogueData 로드 완료");
    }

    private void MonsterDataCSVLoad()
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>("MonsterData"); // CSV 파일명
        MonsterDatas = Managers.CSVLoader.LoadCSV<MonsterData>(textAsset);
    }

    private void StageDataCSVLoad()
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>("StageData"); // CSV 파일명
        StageDatas = Managers.CSVLoader.LoadCSV<StageData>(textAsset);
    }
}