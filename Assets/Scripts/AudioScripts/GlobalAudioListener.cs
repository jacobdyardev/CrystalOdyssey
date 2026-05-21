using UnityEngine;

public class GlobalAudioListener : MonoBehaviour
{
    private void Awake()
    {
        AudioListener[] listeners =
            Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None);

        if (listeners.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}
