using System.Diagnostics.Eventing.Reader;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialPanel;
    public GameObject[] pages;
    public GameObject[] firstButtons;
    private PlayerController player;

    private int currentPage = 0;
    private const string PREF_KEY = "ShowTutorial";

    private void Start()
    {
        if (TutorialState.SkipTutorial)
        {
            tutorialPanel.SetActive(false);
            Time.timeScale = 1f;
            return;
        }

        player = FindFirstObjectByType<PlayerController>();

        bool showTutorial = PlayerPrefs.GetInt(PREF_KEY, 1) == 1;

        if (TutorialState.SkipTutorial || !showTutorial)
        {
            tutorialPanel.SetActive(false);
            ExitTutorialMode();
            return;
        }



        ShowTutorial();

        Time.timeScale = 0f;

        if (showTutorial)
        {
            ShowTutorial();
        }
        else
        {
            tutorialPanel.SetActive(false);
        }
    }

    private void EnterTutorialMode()
    {
        Time.timeScale = 0f;

        if (player != null)
            player.DisableGameplayInput();

        UIState.PushMenu();
        UICursorManager.UpdateCursor();
    }

    private void ExitTutorialMode()
    {
        Time.timeScale = 1f;

        if (player != null)
            player.EnableGameplayInput();


        UIState.PopMenu();
        UICursorManager.UpdateCursor();
    }


    public void ShowTutorial()
    {
        tutorialPanel.SetActive(true);
        currentPage = 0;

        EnterTutorialMode();
        UpdatePages();
    }

    public void NextPage()
    {
        currentPage++;

        if (currentPage >= pages.Length)
        {
            CloseTutorial();
            return;
        }

        UpdatePages();
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);

        ExitTutorialMode();
        Time.timeScale = 1f;

        UIState.PopMenu();
        UICursorManager.UpdateCursor();
    }

    private void UpdatePages()
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == currentPage);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstButtons[currentPage]);
    }
}
