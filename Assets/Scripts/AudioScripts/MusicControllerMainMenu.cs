using UnityEngine;

public class MusicController_MainMenu : MonoBehaviour
{
    public AudioClip mainMenuMusic;

    private void Start()
    {
        if (MusicPlayer.instance != null)
            MusicPlayer.instance.PlayMusic(mainMenuMusic, 0.5f);
    }
}
