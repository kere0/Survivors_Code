using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance; // 싱글톤
    public Action OnGiveStartingSet;
    public Action OnPortalOpen;
    public Action OnMenu;
    public Action<int> OnDismantle;
    public DialogueUI dialogueUI; // 실제 TMP와 DOTween이 있는 클래스
    private void Awake()
    {
        Instance = this;
    }
    public void StartDialogue(int id)
    {
        if (Managers.Data.DialogueDatas.TryGetValue(id, out DialogueData data))
        {
            dialogueUI.ShowDialogue(data.Context, data.Action, data.IsAuto);
        }
        else
        {
            Debug.LogError($"ID {id}에 해당하는 대화 데이터가 없습니다!");
        }
    }

    public void StartDialogue(int id, int amount)
    {
        if (Managers.Data.DialogueDatas.TryGetValue(id, out DialogueData data))
        {
            string richText = string.Format(data.Context, amount);
            dialogueUI.ShowDialogue(richText, data.Action, data.IsAuto);
        }
    }
    public bool HandleAction(string action)
    {
        switch (action)
        {
            case "GiveStartingSet":
                OnGiveStartingSet?.Invoke();
                PlayerController.Instance.isInteracting = false;
                return true;
            case "OpenPortal":
                OnPortalOpen?.Invoke();
                PlayerController.Instance.isInteracting = false;
                return true; 
            case "ShowMenu":
                OnMenu?.Invoke();
                return false;
            case "End":
                PlayerController.Instance.isInteracting = false;
                return true;
        }
        return true;
    }
    
}