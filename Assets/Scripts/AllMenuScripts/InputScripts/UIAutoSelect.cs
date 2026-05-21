using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class UIAutoSelect : MonoBehaviour
{
    public GameObject firstButton;

    void OnEnable()
    {
        if (UIFocusLock.InputFieldFocused)
            return;

        if (firstButton == null)
            return;

        StartCoroutine(SelectNextFrame());
    }

    IEnumerator SelectNextFrame()
    {
        yield return null;

        EventSystem.current.SetSelectedGameObject(firstButton);
    }
}
