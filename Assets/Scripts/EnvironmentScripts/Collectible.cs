using UnityEngine;

public class Collectible : MonoBehaviour
{
    // Gem FX
    public ParticleSystem pickupParticles;
    public AudioClip pickupSound;
    private GemUI gemUI;

    // Gem Float / Spin settings
    public float floatAmplitude = 0.15f;   // how far it moves up/down
    public float floatFrequency = 2f;      // speed of bobbing

    private bool collected = false;

    // Store base position so it bobs around this point
    private Vector3 startPos;
    private float floatOffset; // random phase so multiple coins aren't in sync

    [SerializeField] private string collectibleId;
    public string ID => collectibleId;


    private void Awake()
    {
        // Gem UI
        gemUI = FindFirstObjectByType<GemUI>();

        // Cache starting position for bobbing
        startPos = transform.position;

        // Randomize phase so all collectibles don't bob identically
        floatOffset = Random.Range(0f, Mathf.PI * 2f);

        if (string.IsNullOrEmpty(collectibleId))
        {
            collectibleId = gameObject.name + "_" + transform.position;
        }

    }

    private void Update()
    {
        if (collected) return;

        // Float / Bob
        float t = Time.time * floatFrequency + floatOffset;
        float yOffset = Mathf.Sin(t) * floatAmplitude;

        Vector3 pos = startPos;
        pos.y += yOffset;
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
            Collect();
    }

    public void Collect()
    {
        gemUI?.AddGem();

        if (collected) return;
        collected = true;

        CollectibleManager.instance.MarkCollected(this);

        // notify speedrun system
        SpeedrunTimer.instance.OnGemCollected();

        PlayerRespawn respawn = FindFirstObjectByType<PlayerRespawn>();
        if (respawn != null && GameModeManager.IsCasual)
        {
            respawn.UpdateSavedCollectedIds();
        }

        // Play VFX
        if (pickupParticles != null)
            Instantiate(pickupParticles, transform.position, Quaternion.identity);

        // Play SFX
        if (pickupSound != null)
            SFXPlayer.instance.PlaySFX(pickupSound, 0.075f);

        gameObject.SetActive(false);
    }

    public void ResetCollectible()
    {
        collected = false;
        gameObject.SetActive(true);

        // Reset back to base position so float starts from center
        transform.position = startPos;
    }
}
