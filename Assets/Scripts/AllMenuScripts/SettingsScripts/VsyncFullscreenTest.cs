using UnityEngine;
using UnityEngine.InputSystem;

public class VsyncFullscreenTest : MonoBehaviour
{
    void Update()
    {
        // Press F to toggle fullscreen
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            Screen.fullScreen = !Screen.fullScreen;

            Debug.Log(
                "Fullscreen toggled. fullScreen=" + Screen.fullScreen +
                ", mode=" + Screen.fullScreenMode
            );
        }

        // Press V to toggle vsync
        if (Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame)
        {
            bool vsyncOn = QualitySettings.vSyncCount > 0;
            vsyncOn = !vsyncOn;

            QualitySettings.vSyncCount = vsyncOn ? 1 : 0;
            Application.targetFrameRate = vsyncOn ? -1 : 300;

            Debug.Log(
                "VSync toggled. " +
                "vSyncCount=" + QualitySettings.vSyncCount +
                ", targetFrameRate=" + Application.targetFrameRate
            );
        }
    }
}
