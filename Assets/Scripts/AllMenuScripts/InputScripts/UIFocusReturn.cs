using UnityEngine;
using UnityEngine.EventSystems;

public class UIFocusReturn : MonoBehaviour
{
    public GameObject defaultSelected;

    void OnEnable()
    {
        if (UIFocusLock.InputFieldFocused)
            return;

        if (!UIInputMode.UsingGamepad)
            return;

        if (EventSystem.current == null || defaultSelected == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(defaultSelected);
    }
}
