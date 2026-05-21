using UnityEngine;

public class ModeDebugProbe : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("ModeDebugProbe Awake()");
        Debug.Log("game_mode pref = " + PlayerPrefs.GetInt("game_mode", -1));

        GameModeManager.LoadMode();
        Debug.Log("Loaded GameMode = " + GameModeManager.CurrentMode);
    }
}
