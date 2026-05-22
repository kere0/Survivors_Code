using UnityEngine;

public class BossStateMachine
{
    public IBossState CurrentState { get; private set; }

    public void Init(IBossState state)
    {
        CurrentState = state;
        CurrentState.Enter();
    }

    public void ChangeState(IBossState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void Update()
    {
        CurrentState.Update();
    }
}
