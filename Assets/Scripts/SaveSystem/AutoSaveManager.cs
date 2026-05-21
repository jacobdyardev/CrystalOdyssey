using System.Collections.Generic;
using UnityEngine;

public class AutoSaveManager : MonoBehaviour
{
    public PlayerController player;
    public SpeedrunTimer timer;

    private float saveCooldown;
    private const float SAVE_INTERVAL = 0.5f;

    private void Update()
    {
        saveCooldown -= Time.deltaTime;
        if (saveCooldown > 0f)
            return;

        Save();
        saveCooldown = SAVE_INTERVAL;
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    private void Save()
    {
        PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();

        if (timer != null && timer.RunFinished)
        {
            Debug.Log("[AutoSave] Run finished — saving forced new-run state");

            Vector2 spawn = respawn != null ? respawn.spawnPoint : (Vector2)player.transform.position;

            SaveData finishedData = new SaveData
            {
                posX = spawn.x,
                posY = spawn.y,
                timerTime = 0f,
                resolveAsDeath = false,
                collectedIds = new List<string>(),
                checkpoints = new List<Vector2>(),
                forceNewRunAfterFinish = true
            };

            SaveSystem.SaveGame(finishedData);
            return;
        }

        // Normal save path (unchanged)
        player.ResolveQuitOutcome(out Vector2 pos, out bool death);

        SaveData data = new SaveData
        {
            posX = pos.x,
            posY = pos.y,
            timerTime = timer.GetCurrentTime(),
            resolveAsDeath = death,
            collectedIds = CollectibleManager.instance != null
                ? new List<string>(CollectibleManager.instance.GetCollectedIds())
                : null,

            checkpoints = GameModeManager.IsCasual && respawn != null
                ? respawn.GetCheckpoints()
                : null,

            forceNewRunAfterFinish = false
        };

        SaveSystem.SaveGame(data);
    }
}
