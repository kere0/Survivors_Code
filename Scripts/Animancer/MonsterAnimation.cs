using Animancer;
using UnityEngine;

public class MonsterAnimation : CreatureAnimation
{
    [SerializeField] private MonsterAnimData monsterData;

    private LinearMixerState moveMixer1D;
    
    // 외부(Controller)에서 호출해줄 초기화 함수
    protected override void Init()
    {
        moveMixer1D = new LinearMixerState();
        moveMixer1D.Add(monsterData.idle, 0f);
        moveMixer1D.Add(monsterData.move, 1f);
        
        animancer.Play(moveMixer1D);

    }
    public override void PlayMove()
    {
        animancer.Play(moveMixer1D);
    }
    // 이동 애니메이션 업데이트 (매 프레임 호출)
    public override void UpdateMove(float speed)
    {
        currentSpeed = Mathf.Lerp(currentSpeed, speed, Time.deltaTime * speed);
        moveMixer1D.Parameter = speed;
    }
}
