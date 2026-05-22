using System;
using UnityEngine;

public class NPC : MonoBehaviour, Interactable
{
    private ItemInfo[] item = new ItemInfo[3];
    private Outline outline;
    [SerializeField] private UI_QuickSlotManager quickSlotManager;
    [SerializeField] private UI_Enhancement enhancementUI;
    private void Awake()
    {
        TryGetComponent(out outline);
        outline.enabled = false;
    }
    private void Start()
    {
        if (Managers.Data.PlayerDatas.hasReceivedStartingSet == false)
        {
            // if (GameManager.Instance.isAllBattleDataLoaded == false)
            // {
            //     Managers.Data.SetBattleResourceData();
            // }
            // 스타팅 세트 받기
            DialogueManager.Instance.OnGiveStartingSet += ReceivedStartingSet;
            InitItem();
        }
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (outline.enabled == false)
            {
                Canvas_InGameUI.Instance.CloseUI();
                PlayerController.Instance.isInteracting = true;
                outline.enabled = true;
            }
            Interact(other);
            //GetStartingItems(other);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (outline.enabled == true)
            {
                outline.enabled = false;
            }
        }
    }

    private void GetStartingItems()
    {
        //if (Managers.Data.PlayerData.hasReceivedStartingItems == true) return;
        for (int i = 0; i < 3; i++)
        {
            Managers.Data.PlayerDatas.myItems[i] = item[i];
            Managers.Data.PlayerDatas.currentSlotCheck.Add(item[i]);
        }
        Canvas_InGameUI.Instance.inventoryUI.SetData();
    }
    private void InitItem()
    {
        for (int i = 0; i < 3; i++)
        {
            ItemData itemdata = Managers.Data.ItemInfos[(ItemType)i][ItemRarity.Common];

            ItemInfo itemInfo = new ItemInfo
            {
                itemName = itemdata.ItemName,
                rarity = itemdata.Rarity,
                itemType = itemdata.ItemType,
                itemCategory = ItemCategory.Equipment,
                prefabName = itemdata.PrefabName,
                icon = Managers.Resource.Load<Sprite>(itemdata.Icon),
                value = itemdata.MinValue,
                rarityColor = Color.white
            };
            item[i] = itemInfo;
            Debug.Log(item[i].itemName + "아이템 생성");
        }
    }
    public void Interact(Collider other)
    {
        PlayerData playerData = Managers.Data.PlayerDatas;
        // 게임 시작 후
        if(playerData.isFirstGameStart == true)
        {
            // 강화, 분해 선택창
            DialogueManager.Instance.StartDialogue(300);
        }
        else
        {
            // 아이템을 받지 않았을 때
            if (playerData.hasReceivedStartingSet == false)
            {
                DialogueManager.Instance.StartDialogue(100);
            }
            else
            {
                // 장비 착용 완료했을때
                if (playerData.completedSetItemQuest == false)
                {
                    if (playerData.EquipedItem.suit != null && playerData.EquipedItem.boots != null && playerData.EquipedItem.gun != null)
                    {
                        playerData.completedSetItemQuest = true;
                    }
                }
                if (playerData.completedSetItemQuest == true)
                {
                    DialogueManager.Instance.StartDialogue(200);
                }
                // 장비 착용하지 않았을 때
                else
                {
                    DialogueManager.Instance.StartDialogue(101);
                }
            }
        }
    }
    private void ReceivedStartingSet()
    {
        Managers.Data.PlayerDatas.hasReceivedStartingSet = true;
        // TODO 대화 시작
        // 아이템 주기
        GetStartingItems();
        // 스킬주기
        // 스킬 포인트 줌
        SkillManager.Instance.skills[(int)SkillType.DefaultGun].Apply((PlayerController.Instance));
        // 스킬 퀵슬롯 데이터에 저장
        Managers.Data.PlayerDatas.quickSlots[0] = SkillManager.Instance.skills[(int)SkillType.DefaultGun];
        // 스킬 퀵슬롯 장착
        quickSlotManager.quickSlots[0].SetSlot(Managers.Data.PlayerDatas.quickSlots[0]);
        quickSlotManager.quickSlots[0].useSkillFrame.SetActive(true);
        Managers.Data.PlayerDatas.currentQuickslotNum = 0;
        quickSlotManager.currentSkillIndex = Managers.Data.PlayerDatas.currentQuickslotNum;

        DialogueManager.Instance.OnGiveStartingSet -= ReceivedStartingSet;
    }
}
