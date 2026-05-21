using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class MixerBootstrap : MonoBehaviour
{
    public AudioMixer mixer;

    private void Awake()
    {
        // Apply saved values instantly (silent 1st frame)
        ApplySaved();
    }

    private IEnumerator Start()
    {
        // Unity 6.2 needs 1 frame before mixer applies exposed params
        yield return null;

        ApplySaved();
    }

    private void ApplySaved()
    {
        float master = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        mixer.SetFloat("MasterVolume", Mathf.Log10(master) * 20f);
        mixer.SetFloat("MusicVolume", Mathf.Log10(music) * 20f);
        mixer.SetFloat("SFXVolume", Mathf.Log10(sfx) * 20f);
    }
}
