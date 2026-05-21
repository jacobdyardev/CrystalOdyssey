using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class RestartRun : MonoBehaviour
{
    private PlayerInputActions controls;

    private void Awake()
    {
        controls = PlayerController.SharedActions;
    }

    private void OnEnable()
    {
        controls.Player.Restart.performed += OnRestart;
    }

    private void OnDisable()
    {
        controls.Player.Restart.performed -= OnRestart;
    }

    private void OnRestart(InputAction.CallbackContext context)
    {
        if (PauseMenu.IsPaused)
            return;

        SpeedrunTimer.instance?.ResetRunCompletely();
        SaveSystem.DeleteSave(GameModeManager.CurrentMode);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
