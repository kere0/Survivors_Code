using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum StageState
{
    None,
    Clear,
    Lock
}
public class UI_StageInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public StageState stageState = StageState.None;
    [SerializeField] private Button button;
    public int stageNumber;
    public Action<UI_StageInfo> clickAction;
    [SerializeField] private GameObject marker;
    [SerializeField] private GameObject clearMarker;
    [SerializeField] private GameObject lockMarker;
    public TextMeshProUGUI stageText;
    public bool isSelect = false;
    // 마우스 올라갔을때 커지게 함
    private void Awake()
    {
        button.onClick.AddListener(ClickMarker);
    }
    private void ClickMarker()
    {
        if (isSelect == true) return;
        isSelect = true;
        transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        clickAction.Invoke(this);
    }

    public void SetMarker(StageState state)
    {
        switch (state)
        {
            case StageState.None:
                marker.SetActive(true);
                clearMarker.SetActive(false);
                lockMarker.SetActive(false);
                stageState = StageState.None;
                break;
            case StageState.Clear:
                marker.SetActive(false);
                clearMarker.SetActive(true);
                lockMarker.SetActive(false);
                stageState = StageState.Clear;
                break;
            case StageState.Lock:
                marker.SetActive(false);
                clearMarker.SetActive(false);
                lockMarker.SetActive(true);
                stageState = StageState.Lock;
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isSelect == true) return;
        transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
    }
}
