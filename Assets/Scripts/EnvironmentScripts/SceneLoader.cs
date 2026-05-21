using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneNames
{
    public const string Boot = "Boot";
    public const string MainMenu = "MainMenu";
    public const string MainScene = "MainScene";
}

public class SceneLoader : MonoBehaviour
{
    public void LoadMainScene()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
