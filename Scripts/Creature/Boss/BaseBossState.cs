using UnityEngine;

public abstract class BaseBossState : IBossState
{
    protected BossMonster boss;
    protected BossStateMachine stateMachine;
    protected static readonly int BLEND_MOVE = Animator.StringToHash("BlendMove");
    protected static readonly int SPELLA = Animator.StringToHash("SpellA");
    protected static readonly int SPELLB = Animator.StringToHash("SpellB");
    protected static readonly int IDLE_LAND = Animator.StringToHash("Idle_Land");
    protected static readonly int TO_FLY = Animator.StringToHash("ToFly");
    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
    public virtual void HandleEvent(string eventName) { }
}
