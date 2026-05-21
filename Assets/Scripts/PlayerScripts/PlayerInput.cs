using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private PlayerInputActions controls;

    public Vector2 Move;
    public bool JumpPressed;
    public bool JumpReleased;
    public bool DashPressed;

    private void Awake()
    {
        controls = PlayerController.SharedActions;
    }

    private void OnEnable()
    {
        controls.Player.Move.performed += ctx => Move = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => Move = Vector2.zero;

        controls.Player.Jump.performed += ctx => JumpPressed = true;
        controls.Player.Jump.canceled += ctx => JumpReleased = true;

        controls.Player.Dash.performed += ctx => DashPressed = true;
    }

    private void OnDisable()
    {
        controls.Player.Move.performed -= ctx => Move = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled -= ctx => Move = Vector2.zero;

        controls.Player.Jump.performed -= ctx => JumpPressed = true;
        controls.Player.Jump.canceled -= ctx => JumpReleased = true;

        controls.Player.Dash.performed -= ctx => DashPressed = true;
    }

    public void ResetInputFlags()
    {
        JumpPressed = false;
        JumpReleased = false;
        DashPressed = false;
    }
}
