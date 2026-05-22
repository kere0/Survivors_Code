using System;
using DG.Tweening;
using UnityEngine;

public class UI_Crosshair : MonoBehaviour
{
    public RectTransform crosshair;
    [SerializeField] private GameObject crosshairImage;
    private Vector3 punchScale = new Vector3(-0.035f, -0.035f, -0.035f);
    private Vector3 originScale = new Vector3(0.17f, 0.17f, 0.17f);
    private Vector3 targetScale = new Vector3(0.135f, 0.135f, 0.135f);
    private Sequence fireSequence;
    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            BattleManager.Instance.OnBattleStart += SetAction;
        }
    }
    private void SetAction()
    {
        PlayerController.Instance.mainAutoAttackComponent.OnFire += FireMotion;
    }
    private void Update()
    {
        Vector2 screenPos = Managers.InputManager.inputActions.Player.PointerPosition.ReadValue<Vector2>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(crosshair.parent as RectTransform, screenPos, null, out Vector2 localPos);
        crosshair.localPosition = localPos;
    }

    private void FireMotion(float duration)
    {
        if (fireSequence != null)
        {
            fireSequence.Kill();
        }
        fireSequence = DOTween.Sequence();
        
        fireSequence.Append(crosshairImage.transform.DOScale(targetScale, duration/2).SetEase(Ease.OutQuad));
        
        fireSequence.Append(crosshairImage.transform.DOScale(originScale, duration/2).SetEase(Ease.OutCubic));
        fireSequence.Play();
    }
    private void OnDisable()
    {
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.OnBattleStart -= SetAction;
            }

            if (PlayerController.Instance != null && PlayerController.Instance.mainAutoAttackComponent != null)
            {
                PlayerController.Instance.mainAutoAttackComponent.OnFire -= FireMotion;
            }
        }
    }
}
