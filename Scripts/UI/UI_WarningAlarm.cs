using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UI_WarningAlarm : MonoBehaviour
{
    [SerializeField] private Image warningAlarmImage;
    [SerializeField] private CanvasGroup canvasGroupWarningText;
    public void StartWarningAlarm()
    {
        warningAlarmImage.DOKill();
        canvasGroupWarningText.DOKill();
        
        Sequence sequence = DOTween.Sequence();
        warningAlarmImage.gameObject.SetActive(true);
     
        warningAlarmImage.transform.localScale = Vector3.one * 0.85f;
        // 경고 이미지 켜기
        warningAlarmImage.transform.DOScale(1, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        sequence.Append(warningAlarmImage.DOFade(1, 0.1f));
        sequence.AppendInterval(3f);
        // 경고 이미지 끄기
        sequence.Append(warningAlarmImage.DOFade(0, 0.1f).OnComplete(() =>
        {
            warningAlarmImage.transform.DOKill();
            warningAlarmImage.gameObject.SetActive(false);
            canvasGroupWarningText.gameObject.SetActive(true);
        }));  
        sequence.Append(canvasGroupWarningText.DOFade(1, 0.1f));
        sequence.AppendInterval(3f);
        sequence.Append(canvasGroupWarningText.DOFade(0, 0.1f).OnComplete(() =>
        {
            sequence.Kill();
            canvasGroupWarningText.gameObject.SetActive(false);
        }));
    }
}
