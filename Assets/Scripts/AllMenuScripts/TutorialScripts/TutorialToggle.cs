using UnityEngine;
using UnityEngine.UI;

public class MainMenuTutorialToggle : MonoBehaviour
{
    public Toggle showTutorialToggle;
    private const string PREF_KEY = "ShowTutorial";

    private void Start()
    {
        // Load saved preference (default = ON)
        bool showTutorial = PlayerPrefs.GetInt(PREF_KEY, 1) == 1;
        showTutorialToggle.isOn = showTutorial;

        TutorialState.SkipTutorial = !showTutorial;

        showTutorialToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool value)
    {
        PlayerPrefs.SetInt(PREF_KEY, value ? 1 : 0);
        PlayerPrefs.Save();

        TutorialState.SkipTutorial = !value;
}
}
