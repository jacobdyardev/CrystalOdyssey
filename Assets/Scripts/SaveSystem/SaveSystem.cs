using UnityEngine;

public static class SaveSystem
{
    private const string HARDCORE_SAVE_KEY = "continuous_save_hardcore";
    private const string CASUAL_SAVE_KEY = "continuous_save_casual";

    // INTERNAL KEY RESOLUTION

    private static string GetSaveKey(GameMode mode)
    {
        return mode == GameMode.Casual
            ? CASUAL_SAVE_KEY
            : HARDCORE_SAVE_KEY;
    }

    // SAVE

    public static void SaveGame(SaveData data)
    {
        string key = GetSaveKey(GameModeManager.CurrentMode);
        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(key, json);
        PlayerPrefs.Save();
    }

    // LOAD

    public static SaveData LoadGame(GameMode mode)
    {
        string key = GetSaveKey(mode);

        if (!PlayerPrefs.HasKey(key))
            return null;

        string json = PlayerPrefs.GetString(key);
        return JsonUtility.FromJson<SaveData>(json);
    }

    // EXISTS CHECK

    public static bool HasSave(GameMode mode)
    {
        return PlayerPrefs.HasKey(GetSaveKey(mode));
    }

    // DELETE
    public static void DeleteSave(GameMode mode)
    {
        PlayerPrefs.DeleteKey(GetSaveKey(mode));
    }
}
