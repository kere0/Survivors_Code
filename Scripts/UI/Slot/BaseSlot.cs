using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public enum SlotType
{
    Item,
    Skill,
    Quick
}
public class BaseSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IDropHandler, IEndDragHandler, IPointerEnterHandler,  IPointerExitHandler
{
    public ItemInfo slotItem;
    public SkillInstance skillInstance;
    public Image iconImage;
    public Image outlineImage;
    public TextMeshProUGUI itemEnhanceCountText;
    [SerializeField] public SlotType slotType;
    [SerializeField] public int slotNumber = -1;
    public virtual bool SetSlot(ISlotContent slotContent)
    {
        return false;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        DragManager.Instance.StartDrag(this);
        TooltipManager.Instance.HideTooltip();
    }
    public void OnDrag(PointerEventData eventData)
    {
        DragManager.Instance.OnDrag(eventData.position);
    }

    public void OnDrop(PointerEventData eventData)
    {
        DragManager.Instance.Drop(this);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragManager.Instance.EndDrag();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (DragManager.Instance.IsDragging == true) return;
        if(slotItem == null && skillInstance == null) return;
        if (slotType == SlotType.Item)
        {
            TooltipManager.Instance.ShowItemTooltip(slotItem);
        }
        else if (slotType == SlotType.Skill)
        {
            TooltipManager.Instance.ShowSkillTooltip(skillInstance);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance.HideTooltip();
    }
}
