using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("AUDIO")]
    public Slider sliderMaster;
    public Slider sliderMusic;
    public Slider sliderSFX;

    public AudioMixer audioMixer;
    private const string MASTER = "MasterVolume";
    private const string MUSIC = "MusicVolume";
    private const string SFX = "SFXVolume";

    [Header("VIDEO")]
    public TMP_Dropdown dropdownDisplayMode;
    public Toggle toggleVsync;
    public TMP_Dropdown dropdownResolution;
    public TMP_Dropdown dropdownFpsCap;

    private const string RES_INDEX = "resolutionIndex";
    private Resolution[] resolutions;

    [Header("GAMEPLAY")]
    public Toggle toggleScreenShake;

    [Header("Buttons")]
    public Button buttonBack;

    [Header("Keybinds")]
    public GameObject keybindsPanel;
    public AudioClip clickFX;

    public GameObject settingsMenu;          // Main menu panel
    public GameObject settingsFirstButton;   // First selected UI element

    // ================================
    //            AWAKE
    // ================================
    private void Awake()
    {
        #if UNITY_WEBGL
                dropdownDisplayMode.interactable = false;
        #endif
        // -------- AUDIO LOAD --------
        float masterVal = PlayerPrefs.GetFloat(MASTER, 0.75f);
        float musicVal = PlayerPrefs.GetFloat(MUSIC, 0.75f);
        float sfxVal = PlayerPrefs.GetFloat(SFX, 0.75f);

        sliderMaster.value = masterVal;
        sliderMusic.value = musicVal;
        sliderSFX.value = sfxVal;

        ApplyVolume(MASTER, masterVal);
        ApplyVolume(MUSIC, musicVal);
        ApplyVolume(SFX, sfxVal);

        // -------- VIDEO LOAD --------
        // -------- VIDEO LOAD --------
        #if !UNITY_WEBGL
        int displayMode = PlayerPrefs.GetInt("displayMode", (int)DisplayMode.Borderless);
        dropdownDisplayMode.SetValueWithoutNotify(displayMode);
        dropdownDisplayMode.RefreshShownValue();
        #endif

        bool vsync = PlayerPrefs.GetInt("vsync", 1) == 1;
        toggleVsync.isOn = vsync;

        // -------- GAMEPLAY LOAD --------
        bool shake = PlayerPrefs.GetInt("screenshake", 1) == 1;
        toggleScreenShake.isOn = shake;
        CameraShake.Enabled = shake;

        // -------- FPS CAP LOAD --------
        int savedCap = PlayerPrefs.GetInt("fpsCap", 300);
        int fpsIndex = GetFpsDropdownIndexFromCap(savedCap);

        dropdownFpsCap.SetValueWithoutNotify(fpsIndex);
        dropdownFpsCap.RefreshShownValue();

        dropdownFpsCap.interactable = !toggleVsync.isOn;
    }

    private void Start()
    {
        PopulateResolutions();

        dropdownDisplayMode.onValueChanged.AddListener(ApplyDisplayMode);
        dropdownResolution.onValueChanged.AddListener(ApplyResolution);
        
        toggleVsync.onValueChanged.AddListener(ApplyVsync);
        dropdownFpsCap.onValueChanged.AddListener(ApplyFPSCap);

        toggleScreenShake.onValueChanged.AddListener(ApplyScreenShake);

        sliderMaster.onValueChanged.AddListener(ChangeMaster);
        sliderMusic.onValueChanged.AddListener(ChangeMusic);
        sliderSFX.onValueChanged.AddListener(ChangeSFX);

        dropdownFpsCap.interactable = !toggleVsync.isOn;
    }

    private void OnEnable()
    {
        StartCoroutine(ForceFocus());
    }

    private void PlayMenuSFX()
    {
        if (clickFX != null)
            SFXPlayer.instance.PlaySFX(clickFX, 0.5f);
    }

    private IEnumerator ForceFocus()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(settingsFirstButton);
    }

    // ================================
    //        VIDEO SETTINGS
    // ================================
    public void ApplyDisplayMode(int value)
    {
        PlayerPrefs.SetInt("displayMode", value);
        PlayerPrefs.Save();

    #if !UNITY_WEBGL
        Screen.fullScreenMode = value switch
        {
            (int)DisplayMode.Fullscreen => FullScreenMode.ExclusiveFullScreen,
            (int)DisplayMode.Borderless => FullScreenMode.FullScreenWindow,
            (int)DisplayMode.Windowed => FullScreenMode.Windowed,
            _ => Screen.fullScreenMode
        };
    #endif
    }

    public void ApplyVsync(bool value)
    {
        dropdownFpsCap.interactable = !toggleVsync.isOn;

        QualitySettings.vSyncCount = value ? 1 : 0;
        if (value)
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = -1;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            int cap = PlayerPrefs.GetInt("fpsCap", 300);
            Application.targetFrameRate = cap;
        }

        PlayerPrefs.SetInt("vsync", value ? 1 : 0);
        PlayerPrefs.Save();
    }

    private int GetFpsDropdownIndexFromCap(int cap)
    {
        return cap switch
        {
            300 => 0, // Unlimited
            240 => 1,
            165 => 2,
            144 => 3,
            120 => 4,
            60 => 5,
            30 => 6,
            _ => 0
        };
    }

    public void ApplyFPSCap(int index)
    {
        int cap = index switch
        {
            0 => 300, // Unlimited
            1 => 240,
            2 => 165,
            3 => 144,
            4 => 120,
            5 => 60,
            6 => 30,
            _ => 300
        };

        PlayerPrefs.SetInt("fpsCap", cap);
        PlayerPrefs.Save();

        // Only apply if VSync is OFF
        if (!toggleVsync.isOn)
            Application.targetFrameRate = cap;
    }

    private void PopulateResolutions()
    {
    #if UNITY_WEBGL
            dropdownResolution.ClearOptions();
            dropdownResolution.AddOptions(new System.Collections.Generic.List<string> { "Browser Controlled" });
            dropdownResolution.interactable = false;
    #else
        dropdownResolution.ClearOptions();
        resolutions = Screen.resolutions;

        var options = resolutions
            .Select(r => $"{r.width} x {r.height} @ {r.refreshRateRatio.value}Hz")
            .ToList();

        dropdownResolution.AddOptions(options);

        int savedIndex = PlayerPrefs.GetInt("resolutionIndex", 0);
        dropdownResolution.SetValueWithoutNotify(savedIndex);
        dropdownResolution.RefreshShownValue();
    #endif
    }

    public void ApplyResolution(int index)
    {
    #if !UNITY_WEBGL
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);

        Camera.main?
            .GetComponent<CameraAspectLock>()?
            .SendMessage("ApplyAspect", SendMessageOptions.DontRequireReceiver);

        PlayerPrefs.SetInt("resolutionIndex", index);
        PlayerPrefs.Save();
    #endif
    }

    // ================================
    //        AUDIO SETTINGS
    // ================================
    private void ChangeMaster(float v) => ApplyAndSave(MASTER, v);
    private void ChangeMusic(float v) => ApplyAndSave(MUSIC, v);
    private void ChangeSFX(float v) => ApplyAndSave(SFX, v);

    private void ApplyVolume(string param, float value)
{
    float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
    audioMixer.SetFloat(param, db);
}


    private void ApplyAndSave(string param, float value)
    {
        float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(param, db);
        PlayerPrefs.SetFloat(param, value);
        PlayerPrefs.Save();
    }

    // ================================
    //      GAMEPLAY SETTINGS
    // ================================
    public void ApplyScreenShake(bool value)
    {
        CameraShake.Enabled = value;
        PlayerPrefs.SetInt("screenshake", value ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ================================
    //        KEYBINDS
    // ================================
    public void OpenKeybinds()
    {
        keybindsPanel.SetActive(true);
        UIState.PushMenu();
        UICursorManager.UpdateCursor();

        PlayMenuSFX();
    }

    public void CloseKeybinds()
    {
        PlayMenuSFX();

        UIState.CloseTopMenu();
        UICursorManager.UpdateCursor();
        keybindsPanel.SetActive(false);
        StartCoroutine(ForceFocus());
    }

    // ================================
    //        CLOSE SETTINGS
    // ================================

    public void BackButtonClose()
    {
        PlayMenuSFX();

        UIState.CloseTopMenu();
        UICursorManager.UpdateCursor();
    }
}
