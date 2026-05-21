using UnityEngine;

public static class UICursorManager
{
    public static void UpdateCursor()
    {
        if (UIState.MenuOpen)
        {
            if (UIInputMode.UsingMouse)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                // Controller active in menus
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.None;
            }
        }
        else
        {
            // Gameplay
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
