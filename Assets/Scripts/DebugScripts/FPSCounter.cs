using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FPSCounter : MonoBehaviour
{
    public static FPSCounter instance;

    [Header("UI")]
    public TextMeshProUGUI fpsText;
    public GameObject fpsPanel;

    [Header("Settings")]
    public bool startVisible = false;
    public float updateRate = 0.25f;

    private float timer;
    private bool visible;

    private void Awake()
    {
        instance = this;

        visible = DebugState.DebugVisible;
        UpdateVisibility();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            Toggle();
        }

        if (Gamepad.current != null && Gamepad.current.leftShoulder.wasPressedThisFrame)
        {
            Toggle();
        }

        if (!visible)
            return;

        timer += Time.unscaledDeltaTime;
        if (timer >= updateRate)
        {
            timer = 0f;
            Refresh();
        }
    }

    private void Toggle()
    {
        visible = !visible;
        DebugState.DebugVisible = visible;

        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        if (fpsPanel != null)
            fpsPanel.SetActive(visible);
    }

    private void Refresh()
    {
        float fps = 1f / Time.unscaledDeltaTime;

        fpsText.text =
        $"FPS: {fps:0}\n";
    }
}
