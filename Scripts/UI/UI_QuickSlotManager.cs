using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UI_QuickSlotManager : MonoBehaviour
{
    public List<QuickSlot> quickSlots = new List<QuickSlot>();
    [SerializeField] private Transform slotsParent;
    private PlayerController player;
    public int currentSkillIndex = -1;
    // Cooldown
    private float globalCooldownTime = 5f;
    private float currentCooldown = 0f;
    private bool isCooldown = false;
    public void InitQuickSlots()
    {
        player = PlayerController.Instance;
        Managers.InputManager.inputActions.Player.QuickSlots.performed += OnQuickSlot;
        for(int i = 0; i < quickSlots.Count; i++)
        {
            if (Managers.Data.PlayerDatas.quickSlots.TryGetValue(i, out SkillInstance skill))
            {
                SkillInstance skillInstance = SkillManager.Instance.skills[(int)skill.skillType];
                quickSlots[i].SetSlot(skillInstance);
            }
            quickSlots[i].slotNumber = i;
            quickSlots[i].OnEquipSkill -= CheckDuplicate;
            quickSlots[i].OnEquipSkill += CheckDuplicate;
            quickSlots[i].quickSlotNumText.text = (i+1).ToString();
        }
        UseSkill(Managers.Data.PlayerDatas.currentQuickslotNum, 0);
        currentSkillIndex = Managers.Data.PlayerDatas.currentQuickslotNum;
    }
    private void Update()
    {
        CooldownCheck();
    }

    private void CooldownCheck()
    {
        if (isCooldown == true)
        {
            currentCooldown -= Time.deltaTime;
            
            // 모든 슬롯의 UI 업데이트
            float progress = currentCooldown / globalCooldownTime;
            for (int i = 0; i < quickSlots.Count; i++)
            {
                if (quickSlots[i].skillInstance == null || i == currentSkillIndex) continue;
                quickSlots[i].UpdateCooldown(progress, currentCooldown);
            }
            if (currentCooldown <= 0)
            {
                isCooldown = false;
            }
        }
    }
    private void CheckDuplicate(int slotNum)
    {
        for (int i = 0; i < quickSlots.Count; i++)
        {
            if (slotNum == i) continue;
            if (quickSlots[slotNum].skillInstance == quickSlots[i].skillInstance)
            {
                quickSlots[i].SetSlot(null);
            }
        }
    }
    private void OnQuickSlot(InputAction.CallbackContext ctx = default)
    {
        float value = ctx.ReadValue<float>();
        if (value == 0) return;
        int index = (int)value - 1;
        if (currentSkillIndex == index) return;
        UseSkill(index, globalCooldownTime);
    }
    private void UseSkill(int index, float cooldown)
    {
        if (isCooldown == true) return;
        if (index < 0 || index >= quickSlots.Count) return;
        if (quickSlots[index].skillInstance == null) return;
        if (currentSkillIndex != -1)
        {
            quickSlots[currentSkillIndex].useSkillFrame.SetActive(false);
        }
        currentSkillIndex = index;
        isCooldown = true;
        currentCooldown = cooldown;
        quickSlots[index].skillInstance.UseSkill(player);
        quickSlots[index].useSkillFrame.SetActive(true);
        Managers.Data.PlayerDatas.currentQuickslotNum = index;
        // 모든 퀵슬롯 쿨타임돌게
        // 쿨타임 돌때는 사용못하게
    }
}
