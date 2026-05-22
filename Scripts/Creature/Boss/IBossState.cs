using UnityEngine;

public interface IBossState
{
    void Enter();
    void Update();
    void Exit();
    void HandleEvent(string eventName);
}
