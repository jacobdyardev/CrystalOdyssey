using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private Rigidbody2D rb;

    // Dash settings
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.2f;

    public float wallRefillCooldown = 3f;

    public int maxDashes = 1;

    public AudioClip dashFX;

    // State
    public bool IsDashing { get; private set; }
    public bool CanDash => dashCharges > 0 && cooldownTimer <= 0f;

    private float dashTimer;
    private float cooldownTimer;

    private float wallRefillTimer;

    private int dashCharges;

    private PlayerWall wall;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        wall = GetComponent<PlayerWall>();

        dashCharges = maxDashes;
        cooldownTimer = 0f;
        wallRefillTimer = 0f;
    }

    public void ResetDashOnGround()
    {
        if (cooldownTimer <= 0f)
            dashCharges = maxDashes;
    }

    private void TryWallRefill()
    {
        if (wallRefillTimer > 0f)
            return;

        if (wall != null && wall.IsTouchingWall)
        {
            dashCharges = maxDashes;
            wallRefillTimer = wallRefillCooldown;
        }
    }

    public void TryStartDash(Vector2 inputDir)
    {
        if (!CanDash || IsDashing)
            return;

        Vector2 dashDir;

        if (dashFX != null)
            SFXPlayer.instance.PlaySFX(dashFX, 0.04f);

        // If player provides input, use 8-direction dash
        if (inputDir != Vector2.zero)
        {
            dashDir = inputDir.normalized;
        }
        else
        {
            // No input dash based on facing direction
            dashDir = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        }

        // Stop momentum before dash
        rb.linearVelocity = Vector2.zero;

        // Apply dash velocity
        rb.linearVelocity = dashDir * dashSpeed;

        // DASH DUST
        var anim = GetComponent<AnimationController>();
        if (anim != null)
            anim.SpawnDashDust(rb.linearVelocity);

        IsDashing = true;
        dashTimer = dashDuration;

        // Consume dash
        dashCharges--;

        // Dash cooldown (original)
        cooldownTimer = dashCooldown;
    }
    public void TickDash(float dt)
    {
        // Dash timer
        if (IsDashing)
        {
            dashTimer -= dt;
            if (dashTimer <= 0f)
                IsDashing = false;
        }

        // Dash cooldown
        if (cooldownTimer > 0f)
            cooldownTimer -= dt;

        // Wall refill cooldown
        if (wallRefillTimer > 0f)
            wallRefillTimer -= dt;

        // Wall-based refill check
        TryWallRefill();
    }


    // WALL REFILL

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Walls"))
            return;

        TryWallRefill();
    }
}
