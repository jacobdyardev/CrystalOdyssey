using UnityEngine;
using UnityEngine.InputSystem;

public class InputSanityTest : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            Debug.Log("Keyboard works");

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Debug.Log("Mouse works");

        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
            Debug.Log("Gamepad works");
    }
}
