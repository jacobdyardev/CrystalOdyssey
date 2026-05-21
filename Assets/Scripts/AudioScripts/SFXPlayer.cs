using UnityEngine;
using UnityEngine.Audio;

public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer instance;

    public AudioMixerGroup sfxGroup;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        GameObject obj = new GameObject("SFX_OneShot");
        AudioSource src = obj.AddComponent<AudioSource>();

        src.clip = clip;
        src.volume = volume;
        src.outputAudioMixerGroup = sfxGroup;
        src.spatialBlend = 0f;

        src.Play();
        Destroy(obj, clip.length);
    }
}
