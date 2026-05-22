using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject window;
    [SerializeField] private Button clickButtonPanel;
    public string currentAction;
    private Tween typingTween; // 트윈 제어를 위해 변수 선언

    private void Awake()
    {
        clickButtonPanel.onClick.AddListener(OnClickNext);
    }
    public void ShowDialogue(string context, string action, bool isAutoAction)
    {
        currentAction = action;
        window.SetActive(true);
                
        string finalContext = context.Replace("\\n", "\n");
        dialogueText.text = "";
        // 기존 실행 중인 트윈이 있다면 제거
        if (typingTween != null) typingTween.Kill();

        if (isAutoAction == true)
        {
            ExecuteAction(true);
        }
        float duration = finalContext.Length * 0.05f;
        typingTween = DOTween.To(() => 0, x => { dialogueText.text = finalContext.Substring(0, x);
        }, finalContext.Length, duration).SetEase(Ease.Linear);
    }
    public void OnClickNext()
    {
        if (currentAction == "ShowMenu")
        {
            return;
        }
        // 만약 아직 글자가 나오는 중이라면? 한 번에 다 보여주기 (스킵 기능)
        if (typingTween != null && typingTween.IsActive())
        {
            typingTween.Complete();
            return;
        }
        if (currentAction == null)
        {
            window.SetActive(false);
            return;
        }
        // Action이 대화면 int로 변환
        if (int.TryParse(currentAction, out int nextId))
        {
            DialogueManager.Instance.StartDialogue(nextId);
        }
        else
        {
            ExecuteAction(false);
        }
    }
    private void ExecuteAction(bool isAuto)
    {
        if (string.IsNullOrEmpty(currentAction)) return;

        if (DialogueManager.Instance.HandleAction(currentAction) == true)
        {
            
            // (동시 실행일 때는 보통 창을 바로 닫지 않고 대화를 마저 보여줘야 하니까 체크 필요!)
            if (isAuto == false)
            {
                window.SetActive(false);
            }
        }
        if (currentAction != "ShowMenu")
        {
            currentAction = null; 
        }
    }
}
