using UnityEngine;

public class MusicController_GameScene : MonoBehaviour
{
    public AudioClip gameplayMusic;

    private void Start()
    {
        if (MusicPlayer.instance != null)
            MusicPlayer.instance.PlayMusic(gameplayMusic, 0.5f);
    }
}
