using System;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UI_HUD : MonoBehaviour
{
    public static UI_HUD Instance;
    [SerializeField] private Image expBar;
    [SerializeField] private TextMeshProUGUI levelText;
    public Slider reloadSlider;
    public Image dashBar;
    [SerializeField] private UI_FixedHpBar playerHpBar;

    public GameObject stageInfo;
    [SerializeField] private TextMeshProUGUI selectStageText;
    [SerializeField] private TextMeshProUGUI gameTimerText;
    public Action<float, float> OnFire;
    public ScreenEffect healScreenEffect;
    public ScreenEffect bloodScreenEffect;
    private void Awake()
    {
        Instance = this;
        OnFire -= UpdateReloadSlider;
        OnFire += UpdateReloadSlider;
        
    }
    private void Start()
    {
        SetExp();
        SetLevelText();
        playerHpBar.SetTarget(PlayerController.Instance);
        selectStageText.text = Managers.Data.PlayerDatas.currentStageData.StageName;
        stageInfo.transform.localPosition = new Vector3(0, 37f, 0);
    }
    private void Update()
    {
        SetPosition();
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            gameTimerText.text = Utils.ToTimeString(BattleManager.Instance.battleTime);
        }
    }
    private void SetPosition()
    {
        if (PlayerController.Instance == null) return;
        if (PlayerController.Instance.isDead == true)
        {
            reloadSlider.gameObject.SetActive(false);
        }
        Vector3 worldPos = PlayerController.Instance.Position + Vector3.up * (PlayerController.Instance.Collider.bounds.size.y+ 0.5f);
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        reloadSlider.transform.position = screenPos;
    }
    public void SetExp()
    {
        expBar.fillAmount = Managers.Data.PlayerDatas.currentExp / (100f + Managers.Data.PlayerDatas.level * 10f);
    }

    public void SetLevelText()
    {
        levelText.text = Managers.Data.PlayerDatas.level.ToString();
    }

    private void UpdateReloadSlider(float currentAmmo, float maxAmmo)
    {
        reloadSlider.value = currentAmmo / maxAmmo;
    }
}
