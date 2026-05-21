using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuDebugOverlay : MonoBehaviour
{
    public static MainMenuDebugOverlay instance;

    [Header("UI")]
    public TextMeshProUGUI debugText;
    public GameObject debugPanel;

    [Header("Settings")]
    public bool startVisible = false;
    public float updateRate = 0.25f;

    private float timer;
    private bool visible;

    private PlayerController player;
    private SpeedrunTimer speedrun;

    private void Awake()
    {
        instance = this;

        player = FindFirstObjectByType<PlayerController>();
        speedrun = SpeedrunTimer.instance;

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
        if (debugPanel != null)
            debugPanel.SetActive(visible);
    }

    private void Refresh()
    {
        float fps = 1f / Time.unscaledDeltaTime;

        bool isGrounded = player != null && player.IsGrounded;
        Vector2 velocity = player != null ? player.GetVelocity() : Vector2.zero;

        bool timerRunning = speedrun != null && speedrun.HasStarted;
        int collectedGems = speedrun != null ? speedrun.GetCollectedGems() : 0;

        bool paused = PauseMenu.IsPaused;

        bool tutorialEnabled =
            !PlayerPrefs.HasKey("ShowTutorial") ||
            PlayerPrefs.GetInt("ShowTutorial") == 1;

        debugText.text =
        $"FPS: {fps:0}\n" +
        $"TimeScale: {Time.timeScale}\n\n" +

        $"SYSTEM\n" +
        $"Tutorial Enabled: {tutorialEnabled}\n\n";

    }
}
