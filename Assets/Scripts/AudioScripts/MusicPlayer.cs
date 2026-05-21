using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer instance;

    public AudioMixerGroup musicGroup;
    private AudioSource source;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.outputAudioMixerGroup = musicGroup;
    }

    public void PlayMusic(AudioClip clip, float fade = 0.5f)
    {
        if (clip == null) return;
        StartCoroutine(FadeInMusic(clip, fade));
    }

    private IEnumerator FadeInMusic(AudioClip clip, float duration)
    {
        source.clip = clip;
        source.volume = 0f;
        source.Play();

        float t = 0;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;
        }
    }
}
