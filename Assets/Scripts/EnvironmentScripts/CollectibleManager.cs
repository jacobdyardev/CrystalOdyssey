using System.Collections.Generic;
using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
    private Collectible[] collectibles;
    public static CollectibleManager instance;

    private HashSet<string> collectedIds = new();


private void Awake()
    {
        instance = this;
        // Cache all collectibles under this parent
        collectibles = GetComponentsInChildren<Collectible>(true);
        Debug.Log("Collectibles found: " + collectibles.Length);

        // TEMP: Verify IDs
        foreach (var c in collectibles)
        {
            Debug.Log($"[Collectible ID] {c.ID}");
        }
    }

    private void Start()
    {
        for (int i = 0; i < collectibles.Length; i++)
        {
            for (int j = i + 1; j < collectibles.Length; j++)
            {
                float dist = Vector2.Distance(collectibles[i].transform.position,
                                              collectibles[j].transform.position);
            }
        }
    }

    public int GetCollectedCount()
    {
        return collectedIds.Count;
    }

    public void MarkCollected(Collectible c)
    {
        collectedIds.Add(c.ID);
    }

    public HashSet<string> GetCollectedIds()
    {
        return new HashSet<string>(collectedIds);
    }

    public void ApplyCollectedIds(HashSet<string> ids)
    {
        Debug.Log($"[ApplyCollectedIds] Applying {ids.Count} IDs");

        collectedIds = new HashSet<string>(ids);

        foreach (var c in collectibles)
        {
            if (collectedIds.Contains(c.ID))
            {
                Debug.Log($"[ApplyCollectedIds] Hiding {c.ID}");
                c.gameObject.SetActive(false);
            }
        }
    }

    public void ClearCollectedIds()
    {
        Debug.Log("[ClearCollectedIds] Clearing all collected IDs");
        collectedIds.Clear();
    }

    public int GetGemCount()
    {
        return collectibles.Length;
    }

    public void ResetAllCollectibles()
    {
        Debug.Log("[ResetAllCollectibles] Resetting all collectibles");

        foreach (var c in collectibles)
        {
            c.ResetCollectible();
            c.gameObject.SetActive(true);
        }
    }
}
