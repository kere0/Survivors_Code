using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject openPortal;
    [SerializeField] private GameObject closePortal;
    
    [SerializeField] private GameObject stagePanel;

    private void Start()
    {
        if (Managers.Data.PlayerDatas.isPortalOpen == true)
        {
            openPortal.SetActive(true);
            closePortal.SetActive(false);
        }
        else
        {
            DialogueManager.Instance.OnPortalOpen += PortalOpened;
            openPortal.SetActive(false);
            closePortal.SetActive(true);
        }
    }

    private void PortalOpened()
    {
        PlayerController.Instance.isInteracting = true;
        Managers.Data.PlayerDatas.isPortalOpen = true;
        openPortal.SetActive(true);
        closePortal.SetActive(false);
        DialogueManager.Instance.OnPortalOpen -= PortalOpened;

    }
    private void OnTriggerEnter(Collider other)
    {
        if (Managers.Data.PlayerDatas.isPortalOpen == false) return;
        if (other.CompareTag("Player"))
        {
            Canvas_InGameUI.Instance.CloseUI();
            PlayerController.Instance.isInteracting = true;
            stagePanel.gameObject.SetActive(true);
        }
    }
    
}
