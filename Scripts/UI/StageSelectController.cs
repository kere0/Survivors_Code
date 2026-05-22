using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class StageSelectController : MonoBehaviour
{
    [SerializeField] private List<UI_StageInfo> stageInfos = new List<UI_StageInfo>();
    [SerializeField] private List<Image> stageAreaImage = new List<Image>();
    [SerializeField] private TextMeshProUGUI selectStageText;
    [SerializeField] private Button BattleStartButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject crosshair;
    private Color defaultColor = new Color(0, 0, 0, 0.9f);
    private Color clickedColor = new Color(1, 1, 1, 0.9f);
    public int clickedStage = -1;
    private bool isInit = false;
    private bool isGameStarted = false;
    private void Awake()
    {
        BattleStartButton.onClick.AddListener(BattleStartButtonClick);
        closeButton.onClick.AddListener(CloseButtonClick);
    }
    private void OnEnable()
    {
        if (isInit == false)
        {
            Init();
        }
        SetStage();
    }
    private void CloseButtonClick()
    {
        if (clickedStage != -1)
        {
            stageAreaImage[clickedStage - 1].color = defaultColor;
            stageInfos[clickedStage - 1].isSelect = false;
            clickedStage = -1;
        }
        selectStageText.text = "";
        PlayerController.Instance.isInteracting = false;
        gameObject.SetActive(false);
    }
    private void SetStage()
    {
        int clearStageCount = Managers.Data.PlayerDatas.clearStageCount;
        for (int i = 0; i < stageInfos.Count; i++)
        {
            if (stageInfos[i].stageNumber <= clearStageCount)
            {
                stageInfos[i].SetMarker(StageState.Clear);
            }
            else if(stageInfos[i].stageNumber == clearStageCount + 1)
            {
                if (stageInfos[i].stageNumber == Managers.Data.PlayerDatas.maxStage)
                {
                    stageInfos[clearStageCount].SetMarker(StageState.Lock);
                }
                else
                {
                    stageInfos[clearStageCount].SetMarker(StageState.None);
                }
            }
            else
            {
                stageInfos[i].SetMarker(StageState.Lock);
            }
        }
    }
    private void Init()
    {
        for (int i = 0; i < stageInfos.Count; i++)
        {
            stageInfos[i].stageNumber = i + 1;
            stageInfos[i].clickAction += MarkerClicked;
            stageAreaImage[i].color = defaultColor;
        }
    }
    private void MarkerClicked(UI_StageInfo stageInfo)
    {
        if (stageInfo.stageState == StageState.Lock) return;
        if (Managers.Data.PlayerDatas.clearStageCount >= stageInfo.stageNumber -1)
        {
            // 클릭된게 있을 때
            if (clickedStage != -1)
            {
                stageAreaImage[clickedStage - 1].color = defaultColor;
                stageInfos[clickedStage - 1].isSelect = false;
            }
            clickedStage = stageInfo.stageNumber;
            stageAreaImage[stageInfo.stageNumber - 1].color = clickedColor; 
            selectStageText.text = stageInfo.stageText.text;
            //Managers.Data.PlayerDatas.selectStageName = stageInfo.stageText.text;
        }
    }
    private void BattleStartButtonClick()
    {
        if (clickedStage == -1 || isGameStarted == true) return;
        isGameStarted = true;
        crosshair.SetActive(false);
        Managers.Data.PlayerDatas.isFirstGameStart = true;
        Managers.Data.PlayerDatas.currentStageData = Managers.Data.StageDatas[clickedStage];
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Managers.Instance.Clear();
        SceneManager.LoadSceneAsync("GameScene");
  
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
        {
            GameManager.Instance.gameState = GameState.Battle;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SoundManager.Instance.PlayBGM("BattleBGM");
        }
    }

    private void OnDisable()
    {
        clickedStage = -1;
    }
}
