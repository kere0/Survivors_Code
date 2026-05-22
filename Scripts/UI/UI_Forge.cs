using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Forge : MonoBehaviour
{
    public static UI_Forge Instance;
    public UI_Enhancement enhancementUI;
    public UI_Dismantle dismantleUI;
    [SerializeField] private Button enhancementOpenButton;
    [SerializeField] private Button dismantleOpenButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private GameObject ForgeUiMenu;
    public bool isForgeOpen = false;
    private void Awake()
    {
        Instance = this;
        enhancementOpenButton.onClick.AddListener(EnhancementOpen);
        dismantleOpenButton.onClick.AddListener(DismantleOpen);
        exitButton.onClick.AddListener(CloseButtonClick);
    }
    private void Start()
    {
        DialogueManager.Instance.OnMenu -= ShowSelectMenu;
        DialogueManager.Instance.OnMenu += ShowSelectMenu;
    }

    private void ShowSelectMenu()
    {
        ForgeUiMenu.SetActive(true);
    }

    private void EnhancementOpen()
    {
        isForgeOpen = true;
        enhancementUI.gameObject.SetActive(true);
        Canvas_InGameUI.Instance.inventoryUI.gameObject.SetActive(true);
        DialogueManager.Instance.dialogueUI.dialogueText.text = "강화할 장비를 등록해주세요.";
        ForgeUiMenu.SetActive(false);
    }

    private void DismantleOpen()
    {
        isForgeOpen = true;
        dismantleUI.gameObject.SetActive(true);
        Canvas_InGameUI.Instance.inventoryUI.gameObject.SetActive(true);
        DialogueManager.Instance.dialogueUI.dialogueText.text = "분해할 장비를 등록해주세요";
        ForgeUiMenu.SetActive(false);
    }

    private void CloseButtonClick()
    {
        CloseForge();
        ForgeUiMenu.SetActive(false);
        DialogueManager.Instance.dialogueUI.currentAction = null;
        DialogueManager.Instance.dialogueUI.window.SetActive(false);
    }
    public void CloseForge()
    {
        isForgeOpen = false;
        PlayerController.Instance.isInteracting = false;
        enhancementUI.gameObject.SetActive(false);
        dismantleUI.gameObject.SetActive(false);
    }
}
