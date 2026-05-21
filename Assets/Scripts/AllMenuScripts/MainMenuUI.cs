using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject newGamePanel;       // Hardcore / Casual select
    public GameObject continuePanel;      // Continue Hardcore / Casual

    [Header("New Game Mode UI")]
    public TMPro.TextMeshProUGUI modeDescriptionText;
    public UnityEngine.UI.Button confirmButton;

    [Header("Buttons")]
    public Button continueButton;     // To grey out if no saves
    public CanvasGroup continueCanvasGroup;
    public Button quitButton;

    [Header("Continue Button Visuals")]
    public TMPro.TextMeshProUGUI continueText;

    [Header("Audio")]
    public AudioClip mainMenuFX;

    [Header("Main Menu Focus")]
    public GameObject mainMenuFirstButton;


    private GameMode selectedMode;

    private const string TUTORIAL_PREF = "ShowTutorial";

    private void OnEnable()
    {
        StartCoroutine(ForceMainMenuFocus());
    }

    private IEnumerator ForceMainMenuFocus() {
        yield return null;

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(mainMenuFirstButton);
        }
    }

    private void Start()
    {
        UIState.PushRootMenu();
        UICursorManager.UpdateCursor();

        GameModeManager.LoadMode();
        UpdateContinueButton();
    }

    // ---------------- CONTINUE ----------------

    private void UpdateContinueButton()
    {
        bool hasHardcore = SaveSystem.HasSave(GameMode.Hardcore);
        bool hasCasual = SaveSystem.HasSave(GameMode.Casual);

        bool canContinue = hasHardcore || hasCasual;

        continueButton.interactable = canContinue;
        continueCanvasGroup.blocksRaycasts = canContinue;

        Color txt = continueText.color;
        txt.a = canContinue ? 1f : 0.1f;  // text opacity
        continueText.color = txt;
    }

    private void PlayMenuSFX()
    {
        if (mainMenuFX != null)
            SFXPlayer.instance.PlaySFX(mainMenuFX, 0.5f);
    }


    public void ContinueGame()
    {
        PlayMenuSFX();

        bool hasHardcore = SaveSystem.HasSave(GameMode.Hardcore);
        bool hasCasual = SaveSystem.HasSave(GameMode.Casual);

        if (hasHardcore && hasCasual)
        {
            continuePanel.SetActive(true);
            UIState.PushMenu(CloseContinue);
            UICursorManager.UpdateCursor();
            return;
        }

        if (hasHardcore)
        {
            LoadGame(GameMode.Hardcore);
            return;
        }

        if (hasCasual)
        {
            LoadGame(GameMode.Casual);
        }
    }

    private void CloseContinue()
    {
        continuePanel.SetActive(false);
        UICursorManager.UpdateCursor();

        SetSelectedNextFrame(mainMenuFirstButton);
    }

    public void ContinueHardcore()
    {
        PlayMenuSFX();
        LoadGame(GameMode.Hardcore);
    }

    public void ContinueCasual()
    {
        PlayMenuSFX();
        LoadGame(GameMode.Casual);
    }

    // ---------------- NEW GAME ----------------

    public void OpenNewGame()
    {
        PlayMenuSFX();

        newGamePanel.SetActive(true);

        selectedMode = default;
        confirmButton.interactable = false;
        modeDescriptionText.text = "Select a mode to see details.";

        UIState.PushMenu(CloseNewGame);
        UICursorManager.UpdateCursor();
    }

    private void CloseNewGame()
    {
        newGamePanel.SetActive(false);

        selectedMode = default;
        confirmButton.interactable = false;
        modeDescriptionText.text = "Select a mode to see details.";

        UICursorManager.UpdateCursor();

        SetSelectedNextFrame(mainMenuFirstButton);
    }

    public void SelectHardcore()
    {
        PlayMenuSFX();

        selectedMode = GameMode.Hardcore;
        confirmButton.interactable = true;

        modeDescriptionText.text =
            "<indent=2em><b>Hardcore Mode</b></indent>\n\n" +
            "• No checkpoints\n" +
            "• Death restarts the run\n" +
            "• Designed for mastery\n\n" +
            "Brutal, fair, and uncompromising.";
    }

    public void SelectCasual()
    {
        PlayMenuSFX();

        selectedMode = GameMode.Casual;
        confirmButton.interactable = true;

        modeDescriptionText.text =
            "<indent=2em><b>Casual Mode</b></indent>\n\n" +
            "• Limited checkpoints\n" +
            "• Same challenges\n" +
            "• Same timer\n\n" +
            "Less punishing, still demanding.";
    }

    public void ConfirmNewGame()
    {
        PlayMenuSFX();

        GameModeManager.SetMode(selectedMode);
        SaveSystem.DeleteSave(selectedMode);

        UIState.ResetMenus();
        UICursorManager.UpdateCursor();
        
        StartCoroutine(LoadGameRoutine());
    }

    // ---------------- SHARED LOAD ----------------

    private void LoadGame(GameMode mode)
    {
        GameModeManager.SetMode(mode);
        StartCoroutine(LoadGameRoutine());
    }

    private System.Collections.IEnumerator LoadGameRoutine()
    {
        UIState.ResetMenus();
        UICursorManager.UpdateCursor();

        yield return ScreenFade.FadeOut(0.5f);
        SceneManager.LoadScene("MainScene");
    }

    // ---------------- SETTINGS ----------------

    public void OnToggleTutorial(bool value)
    {
        PlayerPrefs.SetInt(TUTORIAL_PREF, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void OpenSettings()
    {
        PlayMenuSFX();

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        UIState.PushMenu(CloseSettings);
        UICursorManager.UpdateCursor();
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        UICursorManager.UpdateCursor();
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void SetSelectedNextFrame(GameObject go)
    {
        StartCoroutine(SetSelectedNextFrameRoutine(go));
    }

    private IEnumerator SetSelectedNextFrameRoutine(GameObject go)
    {
        yield return null;

        if (go == null)
            yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(go);
    }
}
