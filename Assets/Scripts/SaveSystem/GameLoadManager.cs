using System.Collections.Generic;
using UnityEngine;

public class GameLoadManager : MonoBehaviour
{
    public PlayerController player;
    public SpeedrunTimer timer;

    private void Start()
    {
        SaveData data = SaveSystem.LoadGame(GameModeManager.CurrentMode);
        if (data == null)
            return;

        // ------------------------------
        // NEW: post-finish reset handling
        // ------------------------------
        if (data.forceNewRunAfterFinish)
        {
            Debug.Log("[LOAD] Save marked post-finish. Starting fresh run state.");

            // Reset timer
            timer.SetTime(0f);
            timer.PauseTimer();

            PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();

            // Move to spawn
            Vector2 spawn = respawn != null
                ? respawn.spawnPoint
                : Vector2.zero;

            player.transform.position = spawn;

            // Reset collectibles
            CollectibleManager cm = CollectibleManager.instance;
            if (cm != null)
            {
                cm.ClearCollectedIds();
                cm.ResetAllCollectibles();
            }

            GemUI.instance?.ResetGems();

            // Clear checkpoints (Casual only)
            if (GameModeManager.IsCasual && respawn != null)
                respawn.LoadCheckpoints(new List<Vector2>());

            // IMPORTANT: clear the flag so it only happens once
            data.forceNewRunAfterFinish = false;
            SaveSystem.SaveGame(data);

            return;
        }
        // ------------------------------
        // END new logic
        // ------------------------------

        // Normal restore path (UNCHANGED)
        timer.SetTime(data.timerTime);
        timer.PauseTimer();

        PlayerRespawn normalRespawn = player.GetComponent<PlayerRespawn>();

        if (data.resolveAsDeath)
        {
            normalRespawn?.Die();
            return;
        }

        // Restore player position
        player.transform.position = new Vector2(data.posX, data.posY);

        // Camera correction
        CameraFollow follow = FindFirstObjectByType<CameraFollow>();
        follow?.SnapToTarget();

        CameraLookAhead lookAhead = FindFirstObjectByType<CameraLookAhead>();
        lookAhead?.ResetLookAhead();

        // Restore collectibles
        CollectibleManager normalCM = CollectibleManager.instance;
        if (normalCM != null && data.collectedIds != null)
        {
            normalCM.ApplyCollectedIds(new HashSet<string>(data.collectedIds));
            GemUI.instance?.SyncFromCollectibles();
            timer.SyncCollectedGemsFromManager(); // IMPORTANT
        }

        // Restore checkpoints (Casual only)
        if (GameModeManager.IsCasual && normalRespawn != null && data.checkpoints != null)
        {
            normalRespawn.LoadCheckpoints(data.checkpoints);
        }
    }
}
