using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameInitializer : MonoBehaviour
{
    public static GameInitializer Instance;

    [Header("References")]
    public AudioMixer audioMixer;

    private void Awake()
    {
        if (PlayerController.SharedActions == null)
            PlayerController.SharedActions = new PlayerInputActions();

        PlayerController.SharedActions.UI.Enable();
        PlayerController.SharedActions.Player.Enable();

        Debug.Log("[GameInitializer] Input maps initialized");
    }

    private void Start()
    {
        ApplyStartupSettings();
        SceneManager.LoadScene("MainMenu");
    }

    private void ApplyStartupSettings()
    {
        ApplyDisplayMode();
        ApplyResolution();
        ApplyVSync();
        ApplyAudio();
        ApplyGameplay();
    }

    private void ApplyDisplayMode()
    {
        int mode = PlayerPrefs.GetInt("displayMode", (int)DisplayMode.Borderless);

        Screen.fullScreenMode = mode switch
        {
            (int)DisplayMode.Fullscreen => FullScreenMode.ExclusiveFullScreen,
            (int)DisplayMode.Borderless => FullScreenMode.FullScreenWindow,
            (int)DisplayMode.Windowed => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        Debug.Log($"[GameInitializer] DisplayMode applied: {(DisplayMode)mode}");
    }

    private void ApplyResolution()
    {
        int w = PlayerPrefs.GetInt("resolutionWidth", Screen.currentResolution.width);
        int h = PlayerPrefs.GetInt("resolutionHeight", Screen.currentResolution.height);

        Screen.SetResolution(w, h, Screen.fullScreenMode);
    }

    private void ApplyVSync()
    {
        bool vsync = PlayerPrefs.GetInt("vsync", 1) == 1;
        QualitySettings.vSyncCount = vsync ? 1 : 0;

        if (vsync)
        {
            Application.targetFrameRate = -1;
        }
        else
        {
            int cap = PlayerPrefs.GetInt("fpsCap", 300);
            Application.targetFrameRate = cap;
        }
    }

    private void ApplyAudio()
    {
        float master = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        audioMixer.SetFloat("MasterVolume", ToDb(master));
        audioMixer.SetFloat("MusicVolume", ToDb(music));
        audioMixer.SetFloat("SFXVolume", ToDb(sfx));
    }

    private void ApplyGameplay()
    {
        bool shake = PlayerPrefs.GetInt("screenshake", 1) == 1;
        CameraShake.Enabled = shake;
    }

    private float ToDb(float value)
    {
        return Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
    }    
}
