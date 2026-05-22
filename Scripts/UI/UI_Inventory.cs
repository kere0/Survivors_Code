using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Inventory : MonoBehaviour
{
    private List<InventorySlot> slots = new List<InventorySlot>(); 
    private Transform slotsParent;
    private bool isInventoryInit = false;
    [SerializeField] private TextMeshProUGUI enhanceStoneCountText;
    [SerializeField] private Button sortButton;
    [SerializeField] private Button closeButton;
    private void Awake()
    {
        slotsParent = transform.GetChild(0);
        closeButton.onClick.AddListener(CloseButtonClick);
    }
    void OnEnable()
    {
        if (isInventoryInit == false)
        {
            InventoryInit();
            isInventoryInit = true;
        }
        SetData();
    }
    private void Start()
    {
        sortButton.onClick.AddListener(SortInventory);
    }
    private void CloseButtonClick()
    {
        Time.timeScale = 1f;
        PlayerController.Instance.isMaintenance = false;
        Canvas_InGameUI.Instance.equipmentUI.gameObject.SetActive(false);
        gameObject.SetActive(false);
        if (UI_Forge.Instance.isForgeOpen == true)
        {
            UI_Forge.Instance.CloseForge();
            DialogueManager.Instance.dialogueUI.currentAction = null;
            DialogueManager.Instance.dialogueUI.window.SetActive(false);
        }
    }
    private void InventoryInit()
    {
        for (int i = 0; i < Managers.Data.PlayerDatas.slotCount; i++)
        {
            GameObject slot = Managers.Resource.Instantiate("InventorySlot", slotsParent);
            slots.Add(slot.GetComponent<InventorySlot>());
        }
    }
    public void SetData()
    {
        if (isInventoryInit == true)
        {
            for (int i = 0; i < Managers.Data.PlayerDatas.slotCount; i++)
            {
                slots[i].slotNumber = i;
                slots[i].SetSlot(Managers.Data.PlayerDatas.myItems[i]);
            }
            enhanceStoneCountText.text = Managers.Data.PlayerDatas.enhanceStoneCount.ToString();
        }
    }
    public void EnhanceStoneUpdate()
    {
        enhanceStoneCountText.text = Managers.Data.PlayerDatas.enhanceStoneCount.ToString();
    }
    private void SortInventory()
    {
        Managers.Data.PlayerDatas.myItems.Sort((a, b) =>
        {
            if (a == null) return 1;
            if (b == null) return -1;
            int rarityCompare = b.rarity.CompareTo(a.rarity); // 내림차순 (Legendary → Common)
            if (rarityCompare != 0)
                return rarityCompare;

            return a.itemType.CompareTo(b.itemType); // 오름차순 (Suit → Boots → Gun)
        });
        SetData();
    }
}
