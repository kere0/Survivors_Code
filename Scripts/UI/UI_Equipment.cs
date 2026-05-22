using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Equipment : MonoBehaviour
{
    public static UI_Equipment Instance;
    [SerializeField] private List<EquipmentSlot> slot = new List<EquipmentSlot>();
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI defenseText;
    [SerializeField] private TextMeshProUGUI speedText;
    private void Awake()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        InitEquipmentItem();
    }
    // 장착 아이템 정보가 있으면 세팅
    private void InitEquipmentItem()
    {
        if (Managers.Data.PlayerDatas.EquipedItem.suit != null)
        {
            slot[(int)ItemType.Suit].SetSlot(Managers.Data.PlayerDatas.EquipedItem.suit);
        }
        else
        {
            slot[(int)ItemType.Suit].SetSlot(null);
        }
        if (Managers.Data.PlayerDatas.EquipedItem.boots != null)
        {
            slot[(int)ItemType.Boots].SetSlot(Managers.Data.PlayerDatas.EquipedItem.boots);
        }
        else
        {
            slot[(int)ItemType.Boots].SetSlot(null);
        }
        if (Managers.Data.PlayerDatas.EquipedItem.gun != null)
        {
            slot[(int)ItemType.Gun].SetSlot(Managers.Data.PlayerDatas.EquipedItem.gun);
        }
        else
        {
            slot[(int)ItemType.Gun].SetSlot(null);
        }
    }
    public void SetPlayerInfo(ItemType itemType)
    {
        int value;
        switch (itemType)
        {
            case ItemType.Suit:
                if (Managers.Data.PlayerDatas.EquipedItem.suit == null)
                {
                    value = 0;
                }
                else
                {
                    value = Managers.Data.PlayerDatas.EquipedItem.suit.value;
                }
                defenseText.text = $"방어력 : {value}";
                break;
            case ItemType.Boots:
                if (Managers.Data.PlayerDatas.EquipedItem.boots == null)
                {
                    value = 1;
                }
                else
                {
                    value = 1 + Managers.Data.PlayerDatas.EquipedItem.boots.value;
                }
                speedText.text = $"이동속도 : {value}";
                break;
            case ItemType.Gun:
                if (Managers.Data.PlayerDatas.EquipedItem.gun == null)
                {
                    value = 0;
                    PlayerController.Instance.PlayerWeaponState = PlayerWeaponState.Default;
                }
                else
                {
                    value = Managers.Data.PlayerDatas.EquipedItem.gun.value;
                    PlayerController.Instance.PlayerWeaponState = PlayerWeaponState.Gun;
                }
                damageText.text = $"공격력 : {value}";
                break;
        }
    }
}
