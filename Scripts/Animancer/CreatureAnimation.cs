using Animancer;
using UnityEngine;

public abstract class CreatureAnimation : MonoBehaviour
{
    [SerializeField] protected AnimancerComponent animancer;
    protected float currentSpeed;
    private void Awake()
    {
        TryGetComponent(out animancer);
        Init();
    }
    protected abstract void Init();
    public abstract void PlayMove();

    // 이동 애니메이션 업데이트 (매 프레임 호출)
    public virtual void UpdateMove(float speed) { }
    public virtual void UpdateMove(Vector2 moveInput) { }
    // 공격, 피격 등 단발성 애니메이션
    public void PlayAction(ClipTransition clip)
    {
        animancer.Play(clip);
    }
}
