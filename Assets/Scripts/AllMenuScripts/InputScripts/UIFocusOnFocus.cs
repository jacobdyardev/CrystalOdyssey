using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class UIFocusOnFocus : MonoBehaviour
{
    public GameObject defaultSelected;

    private void Update()
    {
        if (UIFocusLock.InputFieldFocused)
            return;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            return;

        if (UIInputMode.UsingMouse)
            return;

        StartCoroutine(RestoreNextFrame());
    }

    private IEnumerator RestoreNextFrame()
    {
        yield return null;

        if (UIInputMode.UsingMouse)
            yield break;

        if (EventSystem.current != null && defaultSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelected);
        }
    }
}
