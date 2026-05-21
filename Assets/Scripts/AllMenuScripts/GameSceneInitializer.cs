using UnityEngine;

public class GameSceneInitializer : MonoBehaviour
{
    private const string TUTORIAL_PREF = "ShowTutorial";

    private void Start()
    {
        bool showTutorial = PlayerPrefs.GetInt(TUTORIAL_PREF, 1) == 1;

        if (showTutorial)
            return;

        UIState.ResetMenus();
        UICursorManager.UpdateCursor();

        FindFirstObjectByType<PlayerController>()?.EnableGameplayInput();
    }
}
