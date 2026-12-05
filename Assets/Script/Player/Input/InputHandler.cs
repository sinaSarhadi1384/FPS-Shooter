using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private Input inputActions;

    public Vector2 MoveInput => inputActions.Player.Move.ReadValue<Vector2>();

    public Vector2 LookInput => inputActions.Player.Look.ReadValue<Vector2>();

    public bool IsSprinting => inputActions.Player.Sprint.IsPressed();

    public bool IsCrouching => inputActions.Player.Crouch.IsPressed();

    public bool IsProne => inputActions.Player.Prone.IsPressed();

    public event Action JumpPressed;

    private void Awake()
    {
        inputActions = new Input();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Jump.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        inputActions.Player.Jump.performed -= OnJumpPerformed;

        inputActions.Player.Disable();
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    private void OnJumpPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        JumpPressed?.Invoke();
    }
}
