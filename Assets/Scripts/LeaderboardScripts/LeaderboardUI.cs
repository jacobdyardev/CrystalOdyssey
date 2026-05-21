using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    public static LeaderboardUI instance;

    [Header("UI References")]
    public TMP_Text yourTimeText;
    public TMP_Text localLeaderboardText;
    public TMP_Text globalLeaderboardText;
    public GameObject resultsPanel;

    private void Awake()
    {
        instance = this;

        // Hide results at start
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        // Enable mouse cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Called by SpeedrunTimer after run is finished
    public void ShowYourTime(float time, string formattedTime)
    {
        if (yourTimeText != null)
            yourTimeText.text = "Your Time: " + formattedTime;
    }

    public void ShowLocalLeaderboard(string localText)
    {
        if (localLeaderboardText != null)
            localLeaderboardText.text = localText;
    }

    public void ShowGlobalLeaderboard(string globalText)
    {
        if (globalLeaderboardText != null)
            globalLeaderboardText.text = globalText;
    }

    public void ShowPanel()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(true);
    }
}
