using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.InputSystem;

public class SpeedrunTimer : MonoBehaviour
{
    public static SpeedrunTimer instance;
    public bool HasStarted => hasStarted;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject resultsPanel;

    [Header("Submit UI")]
    public UnityEngine.UI.Button submitButton;
    public TMP_Text submitStatusText;
    public TMP_InputField nameInput;

    [Header("Gameplay")]
    public int totalGems = 0;

    private float currentTime = 0f;
    private bool timerRunning = false;
    private bool hasStarted = false;
    private int collectedGems = 0;

    private const string LOCAL_KEY = "speedrun_local";

    private SimpleBoardsLeaderboard simpleBoards;
    private LeaderboardUI leaderboardUI;

    private float lastRunTime = -1f;

    private PlayerController player;

    public bool RunFinished { get; private set; }

    private void Awake()
    {
        instance = this;

        player = FindFirstObjectByType<PlayerController>();
        simpleBoards = SimpleBoardsLeaderboard.instance;
        leaderboardUI = LeaderboardUI.instance;

        if (resultsPanel != null)
            resultsPanel.SetActive(false);

        if (submitButton != null)
            submitButton.interactable = false;
    }

    private void Start()
    {
        if (TutorialState.SkipTutorial)
            Time.timeScale = 1f;

        CollectibleManager cm = FindFirstObjectByType<CollectibleManager>();
        if (cm != null)
            totalGems = cm.GetGemCount();
    }

    private void Update()
    {
        if (timerRunning)
        {
            currentTime += Time.deltaTime;
            timerText.text = FormatTime(currentTime);
        }

        if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame)
        {
            PrintLocalLeaderboardToConsole();
        }
    }

    // TIMER LOGIC
    public void StartTimer()
    {
        if (!hasStarted)
        {
            hasStarted = true;
            timerRunning = true;
        }
    }

    public void SetTime(float time)
    {
        currentTime = time;
        timerText.text = FormatTime(currentTime);
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }

    public void PauseTimer()
    {
        timerRunning = false;
    }

    public void ResetHardcoreRun()
    {
        currentTime = 0f;
        timerText.text = FormatTime(currentTime);

        timerRunning = false;
        hasStarted = false;
        collectedGems = 0;

        Debug.Log("[SpeedrunTimer] Hardcore run fully reset.");
    }

    public void SyncCollectedGemsFromManager()
    {
        CollectibleManager cm = FindFirstObjectByType<CollectibleManager>();
        if (cm != null)
        {
            collectedGems = cm.GetCollectedCount();
            Debug.Log($"[SpeedrunTimer] Synced collectedGems = {collectedGems}");
        }
    }

    public void OnGemCollected()
    {
        collectedGems++;

        if (collectedGems >= totalGems)
            FinishRun();
    }

    private void FinishRun()
    {
        RunFinished = true;

        timerRunning = false;
        lastRunTime = currentTime;

        SaveLocalTime(currentTime);
        StartCoroutine(FinishSequence());
    }

    public void ResetRunCompletely()
    {
        currentTime = 0f;
        collectedGems = 0;

        timerRunning = false;
        hasStarted = false;

        timerText.text = FormatTime(0f);

        lastRunTime = -1f;

        PlayerPrefs.DeleteKey("RUN_PENDING_COMPLETE");
        PlayerPrefs.Save();

        Debug.Log("[SpeedrunTimer] Full run reset");
    }

    public void ResetRunOnDeath()
    {
        if (!GameModeManager.IsCasual)
        {
            ResetRunCompletely();
        }

        Debug.Log("[SpeedrunTimer] ResetRunOnDeath called");
    }

    private IEnumerator FadeStatus()
    {
        yield return new WaitForSeconds(2f);
        if (submitStatusText != null) submitStatusText.text = "";
    }

    public int GetCollectedGems()
    {
        return collectedGems;
    }

    private IEnumerator FinishSequence()
    {
        leaderboardUI.ShowPanel();
        UIState.PushMenu();

        // Freeze player completely
        if (player != null)
            player.FreezePlayer();

        string formatted = FormatTime(currentTime);
        leaderboardUI.ShowYourTime(currentTime, formatted);
        leaderboardUI.ShowLocalLeaderboard(BuildLocalLeaderboard());

        submitButton.interactable = true;

        submitStatusText.text = "Click Submit to upload your time";
        StartCoroutine(FadeStatus());

        yield return simpleBoards.FetchScores((results) =>
        {
            if (results == null || results.Count == 0)
            {
                submitStatusText.text = "Could not refresh leaderboard!";
                return;
            }

            string outText = "";
            int rank = 1;
            int maxEntries = Mathf.Min(10, results.Count);

            for (int i = 0; i < maxEntries; i++)
            {
                var r = results[i];
                outText += $"{rank}. {r.name} — {r.score}\n";
                rank++;
            }

            leaderboardUI.ShowGlobalLeaderboard(outText);
        });

        yield return null;
    }

    // SUBMISSION (TIME MODE STRING)
    public void SubmitRun()
    {
        if (lastRunTime < 0f)
        {
            submitStatusText.text = "No run to submit!";
            return;
        }

        if (simpleBoards == null)
        {
            submitStatusText.text = "Leaderboard service missing!";
            return;
        }

        submitButton.interactable = false;

        string playerName = "Player";
        if (nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text))
        {
            playerName = nameInput.text.Trim();
            if (playerName.Length > 16)
                playerName = playerName.Substring(0, 16);
        }

        string formatted = FormatTime(lastRunTime);

        StartCoroutine(SubmitRoutine(playerName, formatted));

        PlayerPrefs.DeleteKey("RUN_PENDING_COMPLETE");
        PlayerPrefs.Save();
    }

    private IEnumerator SubmitRoutine(string playerName, string formattedTime)
    {
        submitStatusText.text = "Submitting...";

        simpleBoards.SubmitScore(playerName, formattedTime);

        yield return new WaitForSeconds(5f);

        if (!simpleBoards.LastSubmissionSuccessful)
        {
            submitStatusText.text = "Submit failed!";
            Debug.LogError("Server said: " + simpleBoards.LastServerMessage);
            yield break;
        }

        submitStatusText.text = "Submitted! Updating...";

        yield return simpleBoards.FetchScores((results) =>
        {
            if (results == null || results.Count == 0)
            {
                submitStatusText.text = "Could not refresh leaderboard!";
                return;
            }

            string outText = "";
            int rank = 1;
            int maxEntries = Mathf.Min(10, results.Count);

            for (int i = 0; i < maxEntries; i++)
            {
                var r = results[i];
                outText += $"{rank}. {r.name} — {r.score}\n";
                rank++;
            }

            leaderboardUI.ShowGlobalLeaderboard(outText);
        });

        submitStatusText.text = "Done!";
    }

    // TIME FORMAT + LOCAL STORAGE
    private string FormatTime(float t)
    {
        int hours = Mathf.FloorToInt(t / 3600f);
        int minutes = Mathf.FloorToInt((t % 3600f) / 60f);
        float seconds = t % 60f;

        return $"{hours:00}:{minutes:00}:{seconds:00.00}";
    }

    private void SaveLocalTime(float time)
    {
        List<float> times = LoadLocalTimes();
        times.Add(time);
        times.Sort();

        if (times.Count > 10)
            times = times.GetRange(0, 10);

        PlayerPrefs.SetString(LOCAL_KEY, string.Join(",", times));
        PlayerPrefs.Save();
    }

    private List<float> LoadLocalTimes()
    {
        List<float> times = new();

        if (!PlayerPrefs.HasKey(LOCAL_KEY))
            return times;

        string raw = PlayerPrefs.GetString(LOCAL_KEY);
        foreach (string s in raw.Split(','))
        {
            if (float.TryParse(s, out float t))
                times.Add(t);
        }

        return times;
    }

    private string BuildLocalLeaderboard()
    {
        List<float> times = LoadLocalTimes();
        string result = "";

        for (int i = 0; i < times.Count; i++)
            result += $"{i + 1}. {FormatTime(times[i])}\n";

        return result;
    }

    public void PrintLocalLeaderboardToConsole()
    {
        Debug.Log("=== LOCAL LEADERBOARD TIMES ===");

        if (!PlayerPrefs.HasKey(LOCAL_KEY))
        {
            Debug.Log("No local leaderboard times recorded.");
            return;
        }

        string raw = PlayerPrefs.GetString(LOCAL_KEY);
        Debug.Log("Raw Data: " + raw);

        string[] split = raw.Split(',');

        for (int i = 0; i < split.Length; i++)
        {
            if (float.TryParse(split[i], out float t))
            {
                Debug.Log($"{i + 1}. {FormatTime(t)} ({t})");
            }
        }
    }
}
