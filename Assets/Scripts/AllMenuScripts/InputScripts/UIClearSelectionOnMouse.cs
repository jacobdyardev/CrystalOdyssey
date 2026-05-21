using UnityEngine;
using UnityEngine.EventSystems;

public class UIClearSelectionOnMouse : MonoBehaviour
{
    void Update()
    {
        if (UIFocusLock.InputFieldFocused)
            return;

        if (!UIInputMode.UsingMouse)
            return;

        if (EventSystem.current == null)
            return;

        if (EventSystem.current.currentSelectedGameObject != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}
