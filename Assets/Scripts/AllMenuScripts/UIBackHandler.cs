using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIBackHandler : MonoBehaviour
{
    private PlayerInputActions actions;

    public GameObject fallbackFirstButton;

    private void Awake()
    {
        actions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        actions.UI.Enable();
        actions.UI.BackOut.performed += OnBack;
    }

    private void OnDisable()
    {
        actions.UI.BackOut.performed -= OnBack;
        actions.UI.Disable();
    }

    private void OnBack(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        // If we're at the root (main menu), do nothing.
        // This prevents Esc/B from nuking selection/cursor on the base menu.
        if (UIState.HasMenuOpen() && !UIState.CanCloseTopMenu())
            return;

        if (UIState.HasMenuOpen())
        {
            UIState.CloseTopMenu();
            StartCoroutine(RestoreFocusNextFrame());
        }
    }

    private IEnumerator RestoreFocusNextFrame()
    {
        yield return null;

        if (EventSystem.current == null)
            yield break;

        if (EventSystem.current.currentSelectedGameObject == null && fallbackFirstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(fallbackFirstButton);
        }

        UICursorManager.UpdateCursor();
    }
}
