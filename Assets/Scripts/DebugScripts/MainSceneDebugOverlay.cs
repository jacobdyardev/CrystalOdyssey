using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public class MainSceneDebugOverlay : MonoBehaviour
{
    public static MainSceneDebugOverlay instance;

    [Header("UI")]
    public TextMeshProUGUI debugText;
    public GameObject debugPanel; // visuals ONLY

    [Header("Settings")]
    public bool startVisible = false;
    public float updateRate = 0.25f;

    private float timer;
    private bool visible;

    private PlayerController player;
    private SpeedrunTimer speedrun;

    public UnityWebRequest.Result LastResult { get; private set; }
    public long LastHttpCode { get; private set; }
    public string LastError { get; private set; }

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
        // Keyboard
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            Toggle();
        }

        // Gamepad (Select / Back)
        if (Gamepad.current != null && Gamepad.current.selectButton.wasPressedThisFrame)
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

        debugText.text =
            $"FPS: {fps:0}\n" +
            $"TimeScale: {Time.timeScale}\n\n" +

            $"PLAYER\n" +
            $"Grounded: {isGrounded}\n" +
            $"Velocity: {velocity}\n\n" +

            $"RUN\n" +
            $"Timer Running: {timerRunning}\n" +
            $"Collected Gems: {collectedGems}\n\n" +

            $"SYSTEM\n" +
            $"Paused: {paused}\n\n";
    }

}
