using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class SubmitEntryBody
{
    [JsonProperty] public string leaderboardId;
    [JsonProperty] public string playerId;
    [JsonProperty] public string playerDisplayName;
    [JsonProperty] public string score;
    [JsonProperty] public string metadata;
}

public class SimpleBoardsLeaderboard : MonoBehaviour
{
    public static SimpleBoardsLeaderboard instance;

    [Header("SimpleBoards Config")]
    [SerializeField] private string apiKey = "69f66e4e-6e77-403a-aedf-a4d720be105c";
    [SerializeField] private string leaderboardId = "8ff5d24b-38cb-4f16-b909-08de30658602";

    public string ApiKey => apiKey;
    public string LeaderboardId => leaderboardId;

    private const string BASE_URL = "https://api.simpleboards.dev/api";

    // DEBUG FIELDS
    public bool LastSubmissionSuccessful { get; private set; }
    public string LastServerMessage { get; private set; }
    public UnityWebRequest.Result LastResult { get; private set; }
    public long LastHttpCode { get; private set; }
    public string LastError { get; private set; }

    private void Awake()
    {
        instance = this;

        Debug.Log($"BUILD CHECK:\nID={leaderboardId}\nKEY={apiKey}");
    }

    public void SubmitScore(string playerName, string formattedTime)
    {
        StartCoroutine(SubmitEntryRoutine(playerName, formattedTime));
    }

    private IEnumerator SubmitEntryRoutine(string playerName, string formattedTime)
    {
        LastSubmissionSuccessful = false;
        LastServerMessage = "";
        LastResult = UnityWebRequest.Result.InProgress;
        LastHttpCode = -1;
        LastError = "";

        // FORCE IL2CPP TO KEEP THE FIELD VALUE
        string id = leaderboardId;

        var body = new SubmitEntryBody
        {
            leaderboardId = id,
            playerId = playerName,
            playerDisplayName = playerName,
            score = formattedTime,
            metadata = ""
        };

        string json = JsonConvert.SerializeObject(body);
        Debug.Log("JSON BODY BEING SENT:\n" + json);

        UnityWebRequest req = new UnityWebRequest($"{BASE_URL}/entries", "POST");
        req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();

        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("x-api-key", apiKey);

        yield return req.SendWebRequest();

        LastServerMessage = req.downloadHandler.text;
        LastResult = req.result;
        LastHttpCode = req.responseCode;
        LastError = req.error;

        if (req.result == UnityWebRequest.Result.Success)
        {
            LastSubmissionSuccessful = true;
            Debug.Log("SimpleBoards SUCCESS: " + LastServerMessage);
        }
        else
        {
            Debug.LogError("SimpleBoards Error: " + req.error);
            Debug.LogError("Server Response: " + LastServerMessage);
        }
    }

    public IEnumerator FetchScores(System.Action<List<(string name, string score)>> callback)
    {
        LastSubmissionSuccessful = false;
        LastResult = UnityWebRequest.Result.InProgress;
        LastHttpCode = -1;
        LastError = "";

        UnityWebRequest req =
            UnityWebRequest.Get($"{BASE_URL}/leaderboards/{leaderboardId}/entries");

        req.SetRequestHeader("x-api-key", apiKey);

        yield return req.SendWebRequest();

        LastResult = req.result;
        LastHttpCode = req.responseCode;
        LastError = req.error;

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("SimpleBoards Fetch Error: " + req.error);
            callback?.Invoke(new List<(string, string)>());
            yield break;
        }

        string json = req.downloadHandler.text;
        LastServerMessage = json;

        List<SimpleBoardsEntry> parsed =
            JsonConvert.DeserializeObject<List<SimpleBoardsEntry>>(json);

        List<(string name, string score)> results = new();

        foreach (var entry in parsed)
            results.Add((entry.playerDisplayName, entry.score));

        callback?.Invoke(results);
    }

    [System.Serializable]
    public class SimpleBoardsEntry
    {
        public string playerDisplayName;
        public string score;
    }
}
