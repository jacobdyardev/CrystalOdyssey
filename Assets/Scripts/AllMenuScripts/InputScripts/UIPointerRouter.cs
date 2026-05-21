using UnityEngine;
using UnityEngine.InputSystem.UI;

public class UIPointerRouter : MonoBehaviour
{
    private InputSystemUIInputModule ui;

    void Awake()
    {
        ui = GetComponent<InputSystemUIInputModule>();
    }

    void Update()
    {
        if (ui == null)
            return;

        if (UIInputMode.UsingMouse)
        {
            ui.pointerBehavior =
                UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
        }
        else
        {
            ui.pointerBehavior =
                UIPointerBehavior.SingleUnifiedPointer;
        }
    }
}
