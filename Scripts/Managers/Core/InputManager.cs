using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager
{
    public PlayerInputActions inputActions;
    public void Start()
    {
        inputActions = new PlayerInputActions();
		inputActions.Enable();
    }
}
