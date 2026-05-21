using UnityEngine;
using UnityEngine.InputSystem;

public static class UIInputMode
{
    public static bool UsingMouse { get; private set; }
    public static bool UsingGamepad { get; private set; }

    public static bool ModeChangedThisFrame { get; private set; }

    // Called every frame
    public static void Update()
    {
        if (Mouse.current != null &&
            (Mouse.current.delta.ReadValue().sqrMagnitude > 0.0001f ||
             Mouse.current.leftButton.wasPressedThisFrame))
        {
            UsingMouse = true;
            UsingGamepad = false;
        }
    }

    public static void SetMouse()
    {
        UsingMouse = true;
        UsingGamepad = false;
        ModeChangedThisFrame = true;
    }

    // Called by Input Actions (navigate)
    public static void OnNavigate(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        UsingGamepad = true;
        UsingMouse = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
    }


    // Called by Input Actions (point)
    public static void OnPoint(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!UsingMouse)
            ModeChangedThisFrame = true;

        UsingMouse = true;
        UsingGamepad = false;
    }

    // Must be called once per frame (LateUpdate)
    public static void LateUpdateReset()
    {
        ModeChangedThisFrame = false;
    }

    public static void InitializeDefault()
    {
        UsingMouse = true;
        UsingGamepad = false;
        ModeChangedThisFrame = false;
    }
}
