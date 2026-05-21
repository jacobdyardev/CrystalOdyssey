using UnityEngine;

public enum GameMode
{
    Hardcore,
    Casual
}

public static class GameModeManager
{
    private const string MODE_KEY = "game_mode";

    public static GameMode CurrentMode { get; private set; }

    public static void SetMode(GameMode mode)
    {
        CurrentMode = mode;
        PlayerPrefs.SetInt(MODE_KEY, (int)mode);

        Debug.Log("game_mode pref = " + PlayerPrefs.GetInt("game_mode", -1));
    }

    public static void LoadMode()
    {
        CurrentMode = (GameMode)PlayerPrefs.GetInt(MODE_KEY, (int)GameMode.Hardcore);
    }

    public static bool IsCasual => CurrentMode == GameMode.Casual;
    public static bool IsHardcore => CurrentMode == GameMode.Hardcore;
}
