using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerController pc;
    private CollectibleManager collectibleManager;
    private GemUI gemUI;

    public Vector2 spawnPoint;

    public GameObject deathPoofPrefab;
    public AudioClip deathFX;

    private List<Vector2> checkpoints = new();

    private HashSet<string> savedCollectedIds = new();

    [Header("Ground Snap")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float snapRayHeight = 1.5f;
    [SerializeField] private float snapRayDistance = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pc = GetComponent<PlayerController>();
        collectibleManager = FindFirstObjectByType<CollectibleManager>();
        gemUI = FindFirstObjectByType<GemUI>();

        spawnPoint = transform.position;
    }

    public void UpdateSavedCollectedIds()
    {
        savedCollectedIds = CollectibleManager.instance.GetCollectedIds();
        Debug.Log($"[RESPAWN SNAPSHOT] Saved {savedCollectedIds.Count} crystals");
    }

    // ---------------- DEATH ----------------

    public void Die()
    {
        bool isCasual = GameModeManager.IsCasual;

        if (!GameModeManager.IsCasual)
        {
            SpeedrunTimer.instance?.ResetHardcoreRun();
        }
        else
        {
            SpeedrunTimer.instance?.ResetRunOnDeath();
        }

        // Hardcore resets collectibles
        if (!isCasual)
        {
            CollectibleManager.instance?.ClearCollectedIds();
            gemUI?.ResetGems();
            collectibleManager?.ResetAllCollectibles();
        }

        StartCoroutine(RespawnRoutine());

        if (deathFX != null)
            SFXPlayer.instance.PlaySFX(deathFX, 0.05f);
    }

    // ---------------- CHECKPOINTS ----------------

    // RETURNS true if this checkpoint was newly activated
    public bool TrySetCheckpoint(Vector2 position)
    {
        if (!GameModeManager.IsCasual)
            return false;

        // Prevent duplicates / re-activating same checkpoint
        if (checkpoints.Count > 0 &&
            Vector2.Distance(checkpoints[^1], position) < 0.1f)
            return false;

        checkpoints.Add(position);

        // Save crystal state at this checkpoint
        savedCollectedIds = CollectibleManager.instance.GetCollectedIds();

        return true;
    }

    private Vector2 GetCasualRespawnPoint(float deathY)
    {
        if (checkpoints.Count == 0)
            return spawnPoint;

        // First checkpoint exception
        if (checkpoints.Count == 1)
            return checkpoints[0];

        // Find closest checkpoint behind death point
        for (int i = checkpoints.Count - 1; i >= 0; i--)
        {
            if (checkpoints[i].y <= deathY)
                return checkpoints[i];
        }

        // Clamp to earliest checkpoint
        return checkpoints[0];
    }

    // ---------------- GROUND SNAP ----------------

    private Vector2 SnapToGround(Vector2 pos)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            pos + Vector2.up * snapRayHeight,
            Vector2.down,
            snapRayDistance,
            groundLayer
        );

        if (hit.collider != null)
        {
            Collider2D col = GetComponent<Collider2D>();
            float yOffset = col.bounds.extents.y;
            return new Vector2(hit.point.x, hit.point.y + yOffset + 0.02f);
        }

        return pos;
    }

    // ---------------- SAVE / LOAD ----------------

    public List<Vector2> GetCheckpoints()
    {
        return new List<Vector2>(checkpoints);
    }

    public void LoadCheckpoints(List<Vector2> loaded)
    {
        checkpoints.Clear();

        if (loaded != null)
            checkpoints.AddRange(loaded);
    }

    // ---------------- RESPAWN ----------------

    private IEnumerator RespawnRoutine()
    {
        if (deathPoofPrefab != null)
            Instantiate(deathPoofPrefab, transform.position, Quaternion.identity);

        pc.enabled = false;
        GetComponentInChildren<SpriteRenderer>().enabled = false;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSecondsRealtime(0.5f);
        yield return ScreenFade.FadeOut(0.5f);

        Vector2 respawnPos = spawnPoint;

        if (GameModeManager.IsCasual)
        {
            Vector2 raw = GetCasualRespawnPoint(transform.position.y);
            respawnPos = SnapToGround(raw);

            CollectibleManager.instance.ApplyCollectedIds(savedCollectedIds);

            Debug.Log($"[Post-Respawn] Collected IDs: " +
                CollectibleManager.instance.GetCollectedCount());

            SpeedrunTimer.instance?.SyncCollectedGemsFromManager();
        }

        transform.position = respawnPos;
        rb.linearVelocity = Vector2.zero;

        // ---------------- FIX: CLEAR HELD INPUT ----------------
        if (PlayerController.SharedActions != null)
        {
            PlayerController.SharedActions.Player.Disable();
            PlayerController.SharedActions.Player.Enable();
        }
        // -------------------------------------------------------

        GetComponentInChildren<SpriteRenderer>().enabled = true;
        yield return new WaitForSecondsRealtime(0.5f);
        yield return ScreenFade.FadeIn(0.5f);
        yield return new WaitForSecondsRealtime(0.05f);

        pc.enabled = true;
    }
}
