using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused = false;

    [Header("UI")]
    public GameObject pauseCanvas;
    public GameObject settingsPanel;

    [Header("Audio")]
    public AudioClip pauseOpenFX;
    public AudioClip pauseButtonFX;

    private PlayerController player;
    private PlayerInputActions controls;

    private bool canPause = true;
    private bool hasInitialized = false;

    public Toggle tutorialToggle;
    private const string TUTORIAL_PREF = "ShowTutorial";

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerController>();
        controls = PlayerController.SharedActions;
    }

    private void Start()
    {
        InitializePauseState();
        StartCoroutine(EnablePauseAfterFrame());

        tutorialToggle.isOn =
            PlayerPrefs.GetInt(TUTORIAL_PREF, 1) == 1;

        tutorialToggle.onValueChanged.AddListener(OnTutorialToggleChanged);
    }

    private void OnEnable()
    {
        tutorialToggle.isOn =
            PlayerPrefs.GetInt(TUTORIAL_PREF, 1) == 1;
    }

    private void OnDestroy()
    {
        if (controls != null)
            controls.UI.Pause.performed -= OnPause;
    }

    // ----------------------------------------------------
    // Initialization
    // ----------------------------------------------------

    private void InitializePauseState()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (pauseCanvas != null)
            pauseCanvas.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Ensure menu stack is clean on start
        UIState.ResetMenus();
        UICursorManager.UpdateCursor();

        controls.UI.Enable();
    }

    // ----------------------------------------------------
    // Input
    // ----------------------------------------------------

    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (!hasInitialized)
            return;

        if (!ctx.performed)
            return;

        if (!canPause)
            return;

        // If settings are open, close them first
        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        TogglePause();
    }

    // ----------------------------------------------------
    // Pause Logic
    // ----------------------------------------------------

    public void TogglePause()
    {
        IsPaused = !IsPaused;

        pauseCanvas.SetActive(IsPaused);
        Time.timeScale = IsPaused ? 0f : 1f;

        if (IsPaused)
        {
            UIState.PushMenu();
            player.DisableGameplayInput();
            EnableUIMaps();
        }
        else
        {
            UIState.PopMenu();
            player.EnableGameplayInput();
        }

        UICursorManager.UpdateCursor();

        if (pauseOpenFX != null)
            SFXPlayer.instance.PlaySFX(pauseOpenFX, 0.5f);
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        TogglePause();

        if (pauseButtonFX != null)
            SFXPlayer.instance.PlaySFX(pauseButtonFX, 0.5f);
    }

    // ----------------------------------------------------
    // Settings Menu
    // ----------------------------------------------------

    public void OpenSettings()
    {
        pauseCanvas.SetActive(false);
        settingsPanel.SetActive(true);

        UIState.PushMenu();
        UICursorManager.UpdateCursor();

        EnableUIMaps();

        if (pauseButtonFX != null)
            SFXPlayer.instance.PlaySFX(pauseButtonFX, 0.5f);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (!IsPaused)
            return;

        if (pauseCanvas != null)
            pauseCanvas.SetActive(true);

        if (player != null)
            player.DisableGameplayInput();

        if (pauseButtonFX != null)
            SFXPlayer.instance.PlaySFX(pauseButtonFX, 0.5f);
    }

    // ----------------------------------------------------
    // Tutorial Toggle
    // ----------------------------------------------------

    private void OnTutorialToggleChanged(bool value)
    {
        PlayerPrefs.SetInt(TUTORIAL_PREF, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ----------------------------------------------------
    // Scene / Navigation
    // ----------------------------------------------------

    public void Restart()
    {
        Time.timeScale = 1f;
        IsPaused = false;

        SaveSystem.DeleteSave(GameModeManager.CurrentMode);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        if (pauseButtonFX != null)
            SFXPlayer.instance.PlaySFX(pauseButtonFX, 0.5f);
    }

    public void MainMenu()
    {
        if (pauseButtonFX != null)
            SFXPlayer.instance.PlaySFX(pauseButtonFX, 0.5f);

        canPause = false;
        Time.timeScale = 0f;

        StartCoroutine(ReturnToMenuRoutine());
    }

    // ----------------------------------------------------
    // Input Maps
    // ----------------------------------------------------
    private void EnableUIMaps()
    {
        controls.Player.Disable();
        controls.UI.Enable();
    }

    // ----------------------------------------------------
    // Coroutines
    // ----------------------------------------------------

    private IEnumerator EnablePauseAfterFrame()
    {
        yield return null;

        controls.UI.Enable();
        hasInitialized = true;
        controls.UI.Pause.performed += OnPause;
    }

    private IEnumerator ReturnToMenuRoutine()
    {
        yield return ScreenFade.FadeOut(0.5f);
        SceneManager.LoadScene("MainMenu");
    }
}
