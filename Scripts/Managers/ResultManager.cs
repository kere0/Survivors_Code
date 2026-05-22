using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private GameObject resultTitle;
    [SerializeField] private CanvasGroup resultPanel;

    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI aliveText;
    
    [SerializeField] private TextMeshProUGUI totalDamageText;
    [SerializeField] private TextMeshProUGUI totalKillText;
    
    [SerializeField] private TextMeshProUGUI acquiredLegendText;
    [SerializeField] private TextMeshProUGUI acquiredRareText;
    [SerializeField] private TextMeshProUGUI acquiredCommonText;
    
    [SerializeField] private TextMeshProUGUI enhanceStoneText;

    [SerializeField] private Button hubSceneButton;
    
    [SerializeField] private GameObject crosshair;
    private bool isButtonClicked = false;
    private void Awake()
    {
        hubSceneButton.onClick.AddListener(HubSceneButtonClick);
        resultTitle.transform.localPosition = new Vector3(0f, 630f, 0f);
        resultPanel.alpha = 0f;
    }

    void Start()
    {
        resultTitle.transform.DOLocalMoveY(430f, 1f).SetEase(Ease.InOutQuad).
            OnComplete(()=> resultPanel.DOFade(1f, 0.5f).SetEase(Ease.OutQuad));
        SetResultInfoText();
    }
    private void SetResultInfoText()
    {
        PlayerData playerData = Managers.Data.PlayerDatas;
        if (playerData.isWin == true)
        {
            resultText.text = "승리";
        }
        else
        {
            resultText.text = "패배";
        }
        aliveText.text = Utils.ToTimeString(playerData.aliveTime);
        totalDamageText.text = $"가한 피해 : {Utils.ToUnitString(playerData.totalDamage)}";
        totalKillText.text = $"처치한 적 : {playerData.totalKillMonsterCount}";
        
        AcquiredItemResult(acquiredLegendText, ItemRarity.Legendary);
        AcquiredItemResult(acquiredRareText, ItemRarity.Rare);
        AcquiredItemResult(acquiredCommonText, ItemRarity.Common);

        enhanceStoneText.text = $"획득한 강화석 : {playerData.currentBattleAcquiredEnhanceStone}";
    }

    private void AcquiredItemResult(TextMeshProUGUI acquiredItemText, ItemRarity targetRarity)
    {
        List<ItemInfo> acquiredItems = Managers.Data.PlayerDatas.currentBattleAcquiredItems;
        int suitCount = acquiredItems.Count(i => i.rarity == targetRarity && i.itemType == ItemType.Suit);
        int bootsCount = acquiredItems.Count(i => i.rarity == targetRarity && i.itemType == ItemType.Boots);
        int gunCount = acquiredItems.Count(i => i.rarity == targetRarity && i.itemType == ItemType.Gun);
        acquiredItemText.text = $"슈츠 : {suitCount}\n부츠 : {bootsCount}\n소총 : {gunCount}";
    }
    private void HubSceneButtonClick()
    {
        if (isButtonClicked == true) return;
        isButtonClicked = true;
        crosshair.SetActive(false);
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Managers.Instance.Clear();
        Managers.Data.PlayerDatas.BattleDataClear();
        SceneManager.LoadSceneAsync("HubScene");
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "HubScene")
        {
            GameManager.Instance.gameState = GameState.Hub;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SoundManager.Instance.PlayBGM("HubBGM");
        }
    }

}
