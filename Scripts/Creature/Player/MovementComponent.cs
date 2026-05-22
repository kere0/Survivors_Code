using UnityEngine;
using UnityEngine.UIElements;

public class MovementComponent
{
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveZ = Animator.StringToHash("MoveZ");
    private PlayerController player;
    private LayerMask layerMask = LayerMask.GetMask("Ground");
    private Vector2 moveActionInput;
    private Vector2 mouseActionInput;
    private Vector3 moveInput;
    private float defaultSpeed = 3.5f;
    private float dashSpeed = 15f;
    
    public MovementComponent(PlayerController player)
    {
        this.player = player;
    }
    public void Update()
    {
        if (player.isKnockback == false)
        {
            if (player.isInteracting == true || player.isMaintenance == true || player.isInCinematic == true)
            {
                player.animator.SetFloat(MoveX, 0, 0.05f, Time.unscaledDeltaTime);
                player.animator.SetFloat(MoveZ, 0, 0.05f, Time.unscaledDeltaTime);
            }
            else
            {
                Move();
            }
        }
        else
        {
            UpdateKnockBack();
        }
        if (player.isInteracting == true || player.isMaintenance == true || player.isInCinematic == true) return;
        Rotate();
    }

    private void Move()
    {
        moveActionInput = Managers.InputManager.inputActions.Player.Move.ReadValue<Vector2>();
        mouseActionInput = Managers.InputManager.inputActions.Player.PointerPosition.ReadValue<Vector2>();
        moveInput = new Vector3(moveActionInput.x, 0, moveActionInput.y).normalized;
        if (player.slowTimer > 0)
        {
            player.slowTimer -= Time.deltaTime;
        }
        else
        {
            player.currentSlowMultiplier = 1f;
        }
        float equipmentSpeed = 0;
        if (Managers.Data.PlayerDatas.EquipedItem.boots != null)
        {
            equipmentSpeed = Managers.Data.PlayerDatas.EquipedItem.boots.value;
        }
        float totalSpeed = defaultSpeed * ((100 + equipmentSpeed * 7) / 100);
        float finalSpeed = totalSpeed * player.currentSlowMultiplier;
        // 1. 최종 이동량 계산
        Vector3 moveStep;
        if (player.isDashing == false)
        {
            moveStep = moveInput * (finalSpeed * Time.deltaTime);
        }
        else
        {
            moveStep = moveInput * (dashSpeed * Time.deltaTime);
        }
    
        // 2. 벽 체크 후 이동 실행
        player.transform.position = GetCheckedPosition(player.transform.position, moveStep);
        
    }
    private void UpdateKnockBack()
    {
        player.elapsed += Time.deltaTime;
        float t = 1f - (player.elapsed / player.knockTime); // 점점 줄어드는 힘
        Vector3 knockStep = player.knockDir * (player.knockPower * t * Time.deltaTime);
        player.transform.position = GetCheckedPosition(player.transform.position, knockStep);
        if (player.elapsed >= player.knockTime)
        {
            player.isKnockback = false;
        }
    }

    private void Rotate()
    {
        Ray ray = Camera.main.ScreenPointToRay(mouseActionInput);
        float aimHeight = 1f;

        Plane targetPlane = new Plane(Vector3.up, new Vector3(0, aimHeight, 0));
        if(targetPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            
            Vector3 playerPos = player.transform.position;
            playerPos.y = aimHeight;
            
            Vector3 mouseDir = hitPoint - playerPos;
            player.aimDir = mouseDir.normalized;
            
            // 1. 캐릭터 회전 (마우스 방향 응시)
            if (mouseDir.sqrMagnitude > 0.0001f)
            {
                player.transform.rotation = Quaternion.LookRotation(mouseDir);
            }
            // 2. 애니메이션 파라미터 계산 (이동 입력 moveInput 기준)
            if (moveInput.sqrMagnitude > 0.0001f) // 이동 방향 체크
            {
                float angle = Vector3.SignedAngle(mouseDir.normalized, moveInput, Vector3.up);

                float inputX = Mathf.Sin(angle * Mathf.Deg2Rad);
                float inputZ = Mathf.Cos(angle * Mathf.Deg2Rad);
                // player.animation.UpdateMove(new Vector2(inputX, inputZ));
                player.animator.SetFloat(MoveX, inputX, 0.05f, Time.deltaTime);
                player.animator.SetFloat(MoveZ, inputZ, 0.05f, Time.deltaTime);
            }
            else
            {
                // 이동 입력이 없을 때는 0으로 수렴 (Idle 상태)
                // player.animation.UpdateMove(new Vector2(0, 0));
                player.animator.SetFloat(MoveX, 0, 0.05f, Time.deltaTime);
                player.animator.SetFloat(MoveZ, 0, 0.05f, Time.deltaTime);
            }
        }
    }

    private Vector3 GetCheckedPosition(Vector3 currentPos, Vector3 step)
    {
        float radius = 0.5f;
        LayerMask wallLayer = LayerMask.GetMask("Wall");
        Vector3 nextPos = currentPos + step;

        // 목적지에 벽이 있다면?
        if (Physics.CheckSphere(nextPos, radius, wallLayer))
        {
            // X축만 이동해보기
            Vector3 nextPosX = currentPos + new Vector3(step.x, 0, 0);
            if (!Physics.CheckSphere(nextPosX, radius, wallLayer))
            {
                return nextPosX;
            }

            // Z축만 이동해보기
            Vector3 nextPosZ = currentPos + new Vector3(0, 0, step.z);
            if (!Physics.CheckSphere(nextPosZ, radius, wallLayer))
            {
                return nextPosZ;
            }

            // 둘 다 막히면 제자리
            return currentPos;
        }
        return nextPos;
    }
}
