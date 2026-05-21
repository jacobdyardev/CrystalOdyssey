using UnityEngine;
using UnityEngine.Audio;

public class AudioInitializer : MonoBehaviour
{
    public AudioMixer audioMixer;

    private const string MASTER = "MasterVolume";
    private const string MUSIC = "MusicVolume";
    private const string SFX = "SFXVolume";

    private void Awake()
    {
        // Load with safe fallback
        float master = PlayerPrefs.GetFloat(MASTER, 0.75f);
        float music = PlayerPrefs.GetFloat(MUSIC, 0.75f);
        float sfx = PlayerPrefs.GetFloat(SFX, 0.75f);

        // Apply immediately BEFORE any music starts
        audioMixer.SetFloat(MASTER, Mathf.Log10(master) * 20f);
        audioMixer.SetFloat(MUSIC, Mathf.Log10(music) * 20f);
        audioMixer.SetFloat(SFX, Mathf.Log10(sfx) * 20f);
    }
}
