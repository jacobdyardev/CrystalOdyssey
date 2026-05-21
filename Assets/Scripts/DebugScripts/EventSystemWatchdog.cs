using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class EventSystemWatchdog : MonoBehaviour
{
    void Update()
    {
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogError("EventSystem GameObject DISABLED");
        }

        var mod = GetComponent<InputSystemUIInputModule>();
        if (mod != null && !mod.enabled)
        {
            Debug.LogError("InputSystemUIInputModule DISABLED");
        }
    }
}
