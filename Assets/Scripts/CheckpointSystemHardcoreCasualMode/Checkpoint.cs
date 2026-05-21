using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    public AudioClip checkpointFX;

    [Header("Visuals")]
    [SerializeField] private ParticleSystem checkpointParticles;

    private bool isActive = false;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        UpdateVisualState();
    }

    private void OnEnable()
    {
        UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        bool isCasual = GameModeManager.IsCasual;

        if (checkpointParticles == null)
            return;

        if (isCasual)
        {
            if (!checkpointParticles.isPlaying)
                checkpointParticles.Play();
        }
        else
        {
            checkpointParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameModeManager.IsCasual)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
        if (respawn == null)
            return;

        bool activated = respawn.TrySetCheckpoint(transform.position);

        // Only trigger once per checkpoint
        if (activated && !isActive)
        {
            isActive = true;

            if (checkpointFX != null)
                SFXPlayer.instance.PlaySFX(checkpointFX, 0.1f);
        }
    }
}