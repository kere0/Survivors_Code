using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;

public class UI_BattleEndDirector : MonoBehaviour
{
    public static UI_BattleEndDirector Instance;
    [Header("UI Controls")]
    [SerializeField] private CanvasGroup gameUIAlpha;
    [SerializeField] private CanvasGroup hpBarUI;
    [SerializeField] private Image fadeImage;            // 암전용 검은색 이미지

    [Header("Camera")]
    [SerializeField] private Camera directorCamera;    // Overlay 카메라 오브젝트

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        directorCamera.gameObject.SetActive(false);
    }
    public void StartGameClearDirector()
    {
        Managers.Data.PlayerDatas.isWin = true;
        BattleManager.Instance.isGameEnd = true;
        PlayerController.Instance.animator.CrossFade("Idle", 0.1f);
        Vector3 dir = Vector3.back;
        Quaternion rot = Quaternion.LookRotation(dir);
        PlayerController.Instance.transform.DORotateQuaternion(rot, 1);
        fadeImage.color = new Color(0, 0, 0, 0);
        Sequence victorySeq = DOTween.Sequence();
        victorySeq.Join(gameUIAlpha.DOFade(0f, 0.5f));
        victorySeq.Join(hpBarUI.DOFade(0f, 1f));
        victorySeq.Join(fadeImage.DOFade(1f, 2f));
        victorySeq.Join(directorCamera.DOOrthoSize(3f, 2f).SetEase(Ease.OutQuad)
            .OnStart(() =>
            {
                Camera.main.cullingMask &= ~(1 << LayerMask.NameToLayer("Player"));
                directorCamera.gameObject.SetActive(true);
            }));
        victorySeq.AppendCallback(() => 
        {
            BattleManager.Instance.warpEffect.gameObject.SetActive(true);
            Vector3 targetPos = PlayerController.Instance.transform.position;
            targetPos.z -= 0.3f;
            BattleManager.Instance.warpEffect.StartEffect(targetPos, 5f);
        });
        victorySeq.AppendInterval(2.5f);
        victorySeq.OnComplete(() =>
        {
            SceneManager.LoadSceneAsync("ResultScene");
            Managers.Data.PlayerDatas.clearStageCount = Managers.Data.PlayerDatas.currentStageData.StageIndex;
            SoundManager.Instance.PlayBGM("ResultBGM");
        });
    }
    public void StartGameOverDirector()
    {
        Managers.Data.PlayerDatas.isWin = false;
        BattleManager.Instance.isGameEnd = true;
        fadeImage.color = new Color(0.3f, 0, 0, 0);
        Sequence victorySeq = DOTween.Sequence();
        victorySeq.Join(gameUIAlpha.DOFade(0f, 0.5f));
        victorySeq.Join(hpBarUI.DOFade(0f, 1f));
        victorySeq.Join(fadeImage.DOFade(1f, 2f));
        victorySeq.Join(directorCamera.DOOrthoSize(3f, 2f).SetEase(Ease.OutQuad)
            .OnStart(() =>
            {
                Camera.main.cullingMask &= ~(1 << LayerMask.NameToLayer("Player"));
                directorCamera.gameObject.SetActive(true);
            }));
        victorySeq.AppendInterval(2f);
        victorySeq.OnComplete(() =>
        {
            SceneManager.LoadSceneAsync("ResultScene");
            SoundManager.Instance.PlayBGM("ResultBGM");
        });
    }
}
