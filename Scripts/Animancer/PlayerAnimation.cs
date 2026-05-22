using Animancer;
using UnityEngine;

public class PlayerAnimation : CreatureAnimation
{
    [SerializeField] private PlayerAnimData playerdata;
    
    private CartesianMixerState moveMixer2D;
    private Vector2 currentInput;
    
    // 외부(Controller)에서 호출해줄 초기화 함수
    protected override void Init()
    {
        moveMixer2D = new CartesianMixerState();
        moveMixer2D.Add(playerdata.aimidle,  new Vector2(0, 0));
        moveMixer2D.Add(playerdata.forward,    new Vector2(0, 1));
        moveMixer2D.Add(playerdata.back,  new Vector2(0, -1));
        moveMixer2D.Add(playerdata.left,  new Vector2(-1, 0));
        moveMixer2D.Add(playerdata.right, new Vector2(1, 0));
   
        animancer.Play(moveMixer2D);
    }
    public override void PlayMove()
    {
        animancer.Play(moveMixer2D);
    }
    // 이동 애니메이션 업데이트 (매 프레임 호출)
    public override void UpdateMove(Vector2 moveInput)
    {
        currentInput = Vector2.Lerp(currentInput, moveInput, Time.deltaTime * 10f);
        moveMixer2D.Parameter = currentInput;
    }
}
