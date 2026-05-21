using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GemUI : MonoBehaviour
{
    public static GemUI instance;

    public TextMeshProUGUI gemText;

    private int currentGems;
    private int totalGems;

    private CollectibleManager manager;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        manager = FindFirstObjectByType<CollectibleManager>();

        if (manager != null)
            totalGems = manager.GetGemCount();
        else
            totalGems = 0;

        UpdateUI();
    }

    public void SetGemCount(int count)
    {
        currentGems = count;
        UpdateUI();
    }

    public void SyncFromCollectibles()
    {
        CollectibleManager cm = CollectibleManager.instance;
        if (cm == null) return;

        currentGems = cm.GetCollectedCount();
        UpdateUI();
    }

    public void AddGem()
    {
        currentGems++;
        UpdateUI();
    }

    public void ResetGems()
    {
        currentGems = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        gemText.text = $"{currentGems} / {totalGems}";
    }
}
