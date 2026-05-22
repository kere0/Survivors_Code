using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DashComponent
{
    private PlayerController player;
    public DashComponent(PlayerController player)
    {
        this.player = player;
    }
    [Header("Settings")]
    private float ghostInterval = 0.03f; // 잔상 생성 간격
    private float AfterImageCount = 5f;   // 잔상 개수
    private float ghostLifeTime = 0.35f;  // 잔상이 머무는 시간
    //
    private float dashCooldown = 1.5f;
    private float gauge = 1.5f;
    private bool isDashOn = true;
    public void Update()
    {
        if (gauge < dashCooldown)
        {
            gauge += Time.deltaTime;
            UI_HUD.Instance.dashBar.fillAmount = gauge / dashCooldown;
        }
        else
        {
            UI_HUD.Instance.dashBar.fillAmount = 1;
            isDashOn = true;
        }
    }
    public void StartDash(InputAction.CallbackContext ctx = default)
    {
        if (player == null || GameManager.Instance.gameState != GameState.Battle) return;
        if (isDashOn == true)
        {
            isDashOn = false;
            gauge = 0;
            UI_HUD.Instance.dashBar.fillAmount = 0;
            player.StartCoroutine(DashGhostCoroutine());
        }
    }
    private IEnumerator DashGhostCoroutine()
    {
        int currentAfterImageCount = 0;
        player.isDashing = true;
        while (currentAfterImageCount < AfterImageCount)
        {
            currentAfterImageCount++;
            // 1. 풀에서 사용 가능한 잔상 가져오기
            PlayerAfterImage afterImage = Managers.Resource.Instantiate("PlayerAfterImagePrefab", pooling: true).GetComponent<PlayerAfterImage>();
            // 2. 위치와 회전값 복사
            afterImage.transform.SetPositionAndRotation(player.transform.position, player.transform.rotation);

            // 3. 모든 스킨드메쉬를 현재 포즈로 굽기 (핵심!)
            for (int i = 0; i < player.allRenderers.Count; i++)
            {
                // 메시 데이터 재사용으로 GC Alloc 최적화
                Mesh mesh = afterImage.ghostMeshFilters[i].sharedMesh;
                if (mesh == null)
                {
                    mesh = new Mesh();
                    afterImage.ghostMeshFilters[i].sharedMesh = mesh;
                }
                player.allRenderers[i].BakeMesh(mesh);
            }
            afterImage.Play(ghostLifeTime);
            
            yield return new WaitForSeconds(ghostInterval);
        }
        player.isDashing = false;
    }
    public void OnDisable()
    {
        if (Managers.InputManager?.inputActions != null)
        {
            Managers.InputManager.inputActions.Player.ShiftButton.performed -= StartDash;
        }
    }
}
