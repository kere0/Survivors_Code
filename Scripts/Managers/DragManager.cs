using UnityEngine;
using UnityEngine.UI;

public class DragManager : MonoBehaviour
{
    public static DragManager Instance;
    private BaseSlot fromSlot;
    public Image dragImage;
    private Vector3 itemImageScale = new Vector3(1.2f, 1.2f, 1.2f);
    private bool isToSlotNull = false;
    public bool IsDragging { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    public void StartDrag(BaseSlot slot)
    {
        if (slot.slotItem == null && slot.skillInstance == null) return;
        IsDragging = true;
        fromSlot = slot;
        if (slot.slotType == SlotType.Item)
        {
            dragImage.sprite = fromSlot.slotItem.icon;
            dragImage.transform.localScale = itemImageScale;
            fromSlot.iconImage.gameObject.SetActive(false);
            fromSlot.outlineImage.gameObject.SetActive(false);
            fromSlot.itemEnhanceCountText.gameObject.SetActive(false);
        }
        else
        {
            if (slot.skillInstance.skillCategory == SkillCategory.Passive || slot.skillInstance.level == 0)
            {
                fromSlot = null;
                return;
            }
            dragImage.sprite = fromSlot.skillInstance.skillIcon;
        }
        dragImage.gameObject.SetActive(true);
    }
    public void OnDrag(Vector2 position)
    {
        if (fromSlot == null) return;
        dragImage.transform.position = position;
    }
    public void Drop(BaseSlot toSlot)
    {
        if (fromSlot == null || toSlot == null) return;
        if (fromSlot == toSlot)
        {
            fromSlot.iconImage.gameObject.SetActive(true);
            if (fromSlot.slotType == SlotType.Item)
            {
                fromSlot.outlineImage.gameObject.SetActive(true);
                if (fromSlot.slotItem.enhanceLevel != 0)
                {
                    fromSlot.itemEnhanceCountText.gameObject.SetActive(true);
                }
            }
            return;
        }
        bool toSlotComplete;
        bool fromSlotComplete;
        switch (toSlot.slotType)
        {
            case SlotType.Item:
                if (fromSlot.slotType != SlotType.Item) return;
                ItemInfo toSlotItem = toSlot.slotItem;
                ItemInfo fromSlotItem = fromSlot.slotItem;
                toSlotComplete = toSlot.SetSlot(fromSlotItem);
                fromSlotComplete = fromSlot.SetSlot(toSlotItem);
                if ((toSlotComplete && fromSlotComplete) == false)
                {
                    Debug.Log("틀렸을때");
                    toSlot.SetSlot(toSlotItem);
                    fromSlot.SetSlot(fromSlotItem);
                    fromSlot.iconImage.gameObject.SetActive(true);
                    fromSlot.outlineImage.gameObject.SetActive(true);
                    if (fromSlot.slotItem.enhanceLevel != 0)
                    {
                        fromSlot.itemEnhanceCountText.gameObject.SetActive(true);
                    }
                }
                dragImage.transform.localScale = Vector3.one;
                break;
            case SlotType.Quick:
                if (fromSlot.slotType == SlotType.Skill)
                {
                    toSlot.SetSlot(fromSlot.skillInstance);
                }
                else if (fromSlot.slotType == SlotType.Quick)
                {
                    SkillInstance toSlotSkill = toSlot.skillInstance;
                    SkillInstance fromSlotSkill = fromSlot.skillInstance;
                    toSlotComplete = toSlot.SetSlot(fromSlotSkill);
                    fromSlotComplete = fromSlot.SetSlot(toSlotSkill);
                    if ((toSlotComplete && fromSlotComplete) == false)
                    {
                        Debug.Log("틀렸을때");
                        toSlot.SetSlot(toSlotSkill);
                        fromSlot.SetSlot(fromSlotSkill);
                    }
                    break;
                }
                break;
        }
    }
    public void EndDrag()
    {
        if (fromSlot != null)
        {
            if (fromSlot.slotItem != null)
            {
                fromSlot.iconImage.gameObject.SetActive(true);
                fromSlot.outlineImage.gameObject.SetActive(true);
                if (fromSlot.slotItem.enhanceLevel != 0)
                {
                    fromSlot.itemEnhanceCountText.gameObject.SetActive(true);
                }
            }
        }
        IsDragging = false;
        dragImage.gameObject.SetActive(false);
        dragImage.sprite = null;
        fromSlot = null;
    }
}
