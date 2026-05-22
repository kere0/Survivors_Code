using TMPro;
using UnityEngine;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance; // 전역 접근용 인스턴스
    
    [SerializeField] private UI_ItemToolTip itemTooltipWindow;
    [SerializeField] private UI_SkillTooltip skillTooltipWindow;
    
    [SerializeField] private RectTransform itemTooltipRect;
    [SerializeField] private RectTransform skillTooltipRect;

    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (itemTooltipWindow.gameObject.activeSelf)
        {
            // 피벗이 (0, 1)로 되어 있다면 이 한 줄로 끝!
            Vector2 screenPos = Managers.InputManager.inputActions.Player.PointerPosition.ReadValue<Vector2>();;
            Vector2 offset = new Vector3(75f, -54f);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(itemTooltipRect.parent as RectTransform, screenPos, null, out Vector2 localPos);
            itemTooltipRect.localPosition = localPos + offset;
        }
        else if (skillTooltipWindow.gameObject.activeSelf)
        {
            Vector2 screenPos = Managers.InputManager.inputActions.Player.PointerPosition.ReadValue<Vector2>();;
            Vector2 offset = new Vector3(162f, -124f);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(skillTooltipRect.parent as RectTransform, screenPos, null, out Vector2 localPos);
            skillTooltipRect.localPosition = localPos + offset;
        }
    }
    public void ShowItemTooltip(ItemInfo itemInfo)
    {
        itemTooltipWindow.gameObject.SetActive(true);
        itemTooltipWindow.SetTooltip(itemInfo);
    }
    public void ShowSkillTooltip(SkillInstance skill)
    {
        skillTooltipWindow.gameObject.SetActive(true);
        skillTooltipWindow.SetTooltip(skill);
    }
    public void HideTooltip()
    {
        if (itemTooltipWindow != null)
            itemTooltipWindow.gameObject.SetActive(false);
        
        if (skillTooltipWindow != null)
            skillTooltipWindow.gameObject.SetActive(false);
    }
}
