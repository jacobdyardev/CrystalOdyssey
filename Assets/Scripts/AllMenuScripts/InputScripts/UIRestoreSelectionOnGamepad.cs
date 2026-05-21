using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIRestoreSelectionOnGamepad : MonoBehaviour
{
    [SerializeField] private GameObject firstButton;

    void Update()
    {
        if (UIFocusLock.InputFieldFocused)
            return;

        if (!UIInputMode.UsingGamepad)
            return;

        if (EventSystem.current == null)
            return;

        // Mouse cleared selection — restore it for controller
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }
}
