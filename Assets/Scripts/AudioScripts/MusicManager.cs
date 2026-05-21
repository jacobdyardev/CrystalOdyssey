using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Playlists")]
    public List<AudioClip> mainMenuPlaylist;
    public List<AudioClip> gameplayPlaylist;

    private List<AudioClip> currentPlaylist;
    private int currentIndex = 0;
    private string currentSceneName;

    private bool hasStartedMusic = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

        Prewarm(mainMenuPlaylist);
        Prewarm(gameplayPlaylist);

        audioSource.playOnAwake = false; // IMPORTANT
    }

    private void Start()
    {
        // IMPORTANT:
        // Delay starting music until AFTER PlayerPrefs & mixers are applied
        StartMusicIfNeeded();
    }

    private void Update()
    {
        if (!audioSource.isPlaying && currentPlaylist != null && currentPlaylist.Count > 0)
        {
            PlayNext();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == currentSceneName)
            return;

        currentSceneName = scene.name;

        if (scene.name == "MainMenu")
            SetPlaylist(mainMenuPlaylist);
        else
            SetPlaylist(gameplayPlaylist);

        // Delay play by 1 frame to ensure mixer is applied
        StartCoroutine(DelayedPlay());
    }
    private IEnumerator DelayedPlay()
    {
        yield return null; // wait 1 frame
        PlayNext();
    }

    private void StartMusicIfNeeded()
    {
        if (hasStartedMusic)
            return;

        hasStartedMusic = true;

        // Decide playlist based on starting scene
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainMenu")
            SetPlaylist(mainMenuPlaylist);
        else
            SetPlaylist(gameplayPlaylist);
    }

    private void Prewarm(List<AudioClip> playlist)
    {
        if (playlist == null) return;

        foreach (var clip in playlist)
        {
            if (clip != null)
                clip.LoadAudioData();
        }
    }

    private void SetPlaylist(List<AudioClip> playlist)
    {
        if (playlist == null || playlist.Count == 0)
            return;

        currentPlaylist = playlist;
        currentIndex = -1; // IMPORTANT
    }

    private void PlayNext()
    {
        if (currentPlaylist == null || currentPlaylist.Count == 0)
            return;

        currentIndex++;
        if (currentIndex >= currentPlaylist.Count)
            currentIndex = 0;

        audioSource.clip = currentPlaylist[currentIndex];
        audioSource.Play();
    }
}
