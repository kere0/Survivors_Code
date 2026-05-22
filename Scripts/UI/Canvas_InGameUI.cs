using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Canvas_InGameUI : MonoBehaviour
{
    public static Canvas_InGameUI Instance;
    public UI_Inventory inventoryUI;
    public UI_Equipment equipmentUI;
    public UI_Skill skillUI;
    [SerializeField] private Button inventoryUIButton;
    [SerializeField] private Button skillUIButton;
    private void Awake()
    {
        Instance = this;
        inventoryUIButton.onClick.AddListener(InventoryButtonClick);
        skillUIButton.onClick.AddListener(SkillButtonClick);
        Managers.InputManager.inputActions.UI.IButton.performed += OnInventoryUI;
        Managers.InputManager.inputActions.UI.KButton.performed += OnSkillUI;
    }
    private void InventoryButtonClick()
    {
        
        OnInventoryUI();
    }
    private void SkillButtonClick()
    {
        OnSkillUI();
    }
    public void OnInventoryUI(InputAction.CallbackContext ctx = default)
    {
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            if (BattleManager.Instance.isBattleStart == false) return;
        }
        if(PlayerController.Instance.isInteracting == true) return;
        bool isVisible = !inventoryUI.gameObject.activeSelf;
        inventoryUI.gameObject.SetActive(isVisible);
        equipmentUI.gameObject.SetActive(isVisible);
        if (isVisible == true)
        {
            Time.timeScale = 0f;
            PlayerController.Instance.isMaintenance = true;
            skillUI.gameObject.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            PlayerController.Instance.isMaintenance = false;
            TooltipManager.Instance.HideTooltip();
        }
    }
    public void OnSkillUI(InputAction.CallbackContext ctx = default)
    {
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            if (BattleManager.Instance.isBattleStart == false) return;
        }
        if(PlayerController.Instance.isInteracting == true) return;
        bool isVisible = !skillUI.gameObject.activeSelf;
        skillUI.gameObject.SetActive(isVisible);
        if (isVisible == true)
        {
            Time.timeScale = 0f;
            PlayerController.Instance.isMaintenance = true;
            inventoryUI.gameObject.SetActive(false);
            equipmentUI.gameObject.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            PlayerController.Instance.isMaintenance = false;
            TooltipManager.Instance.HideTooltip();
        }
    }

    public void CloseUI()
    {
        PlayerController.Instance.isMaintenance = false;
        Time.timeScale = 1f;
        inventoryUI.gameObject.SetActive(false);
        equipmentUI.gameObject.SetActive(false);
        skillUI.gameObject.SetActive(false);
        TooltipManager.Instance.HideTooltip();
    }
    private void OnDisable()
    {
        if (Managers.InputManager?.inputActions != null)
        {
            Managers.InputManager.inputActions.UI.IButton.performed -= OnInventoryUI;
            Managers.InputManager.inputActions.UI.KButton.performed -= OnSkillUI;
        }
    }
}
