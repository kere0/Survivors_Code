using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField] private Button startButton; 
    [SerializeField] private Button exitButton;
    [SerializeField] private GameObject loadingBarPanel;
    [SerializeField] private Image loadingBar;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private GameObject crosshair;
    private bool isTouch = false;
    private void Awake()
    {
        startButton.onClick.AddListener(StartButtonClick);
        exitButton.onClick.AddListener(ExitButtonClick);
        loadingBarPanel.SetActive(false);
    }
    private void Start()
    {
        Managers.Data.StartSetResourceData();
    }
    private void StartButtonClick()
    {
        if (isTouch == false)
        {
            isTouch = true;
            crosshair.SetActive(false);
            StartCoroutine(LoadScene());
        }
    }

    private void ExitButtonClick()
    {
        Application.Quit();
    }
    IEnumerator LoadScene()
    {
        loadingBarPanel.SetActive(true);
        Managers.Data.StartSetResourceData();
        AsyncOperation op = SceneManager.LoadSceneAsync("HubScene");

        op.allowSceneActivation = false;
        float fakeProgress = 0f;
        bool isDataLoaded = false;
        if (GameManager.Instance.isAllStartDataLoaded == false)
        {
            GameManager.Instance.OnGameStart += () => { isDataLoaded = true; };
        }
        else
        {
            isDataLoaded = true;
        }
        while (op.isDone == false)
        {
            // 씬 로딩 진행도 (0 ~ 0.9)
            float realProgress = Mathf.Clamp01(op.progress / 0.9f);

            // 70%까지는 그냥 자동 증가
            if (fakeProgress < 0.7f)
            {
                fakeProgress += Time.deltaTime;
            }
            else
            {
                // 데이터 로드 끝나면 100%까지
                if (isDataLoaded == true)
                {
                    fakeProgress = Mathf.MoveTowards(fakeProgress, 1f, Time.deltaTime);
                }
            }
            // UI 업데이트
            float finalProgress = Mathf.Min(fakeProgress, realProgress);
            loadingBar.fillAmount = finalProgress;
            loadingText.text = Mathf.Round(finalProgress * 100) + "%";
            // 100% 되면 씬 전환
            if (finalProgress >= 1f)
            {
                op.allowSceneActivation = true;
                GameManager.Instance.gameState = GameState.Hub;
                SoundManager.Instance.PlayBGM("HubBGM");
            }
            yield return null;
        }
    }
}
