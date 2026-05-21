using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerWall wall; // <-- new reference

    // Movement settings
    public float moveSpeed;
    public float acceleration;
    public float airAcceleration;

    // Apex modifiers
    public float apexBonus = 1.3f; // multiplier
    public float apexThreshold = 4f; // velocity range where bonus applies
    public float apexGravityMultiplier = 0.45f; // reduces gravity at peak
    public float apexMaxSpeedBonus = 1.15f; // multiplier to max speed at apex

    // Gravity settings
    public float gravityScale;
    public float fallGravityMultiplier;
    public float maxFallSpeed;

    public AudioClip walkFX;
    public float walkFXInterval = 0.5f;
    private float walkTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        wall = GetComponent<PlayerWall>(); // <-- initialize wall reference
    }

    // Called by PlayerController
    public void ApplyMovement(float dt, bool isGrounded, Vector2 input)
    {
        Vector2 vel = rb.linearVelocity;
        walkTimer -= Time.deltaTime;
        if (walkTimer <= 0)
        {
            if (walkFX != null)
                if (input.x != 0 && isGrounded)
                    SFXPlayer.instance.PlaySFX(walkFX, 0.25f);
            walkTimer = walkFXInterval;
        }

        // --- Horizontal movement ---
        float targetSpeed = input.x * moveSpeed;
        float accel = isGrounded ? acceleration : airAcceleration;

        if (Mathf.Abs(vel.x) < 0.1f && input.x == 0)
            vel.x = 0f;

        // Reverse boost (faster acceleration when flipping direction)
        if (Mathf.Sign(targetSpeed) != Mathf.Sign(vel.x) && vel.x != 0)
        {
            accel *= 1.6f; // tweak 1.5–2.0f
        }

        // Slow down gradually when no input
        if (input.x == 0)
        {
            float friction = isGrounded ? 14f : 6f; // tweak values
            vel.x = Mathf.MoveTowards(vel.x, 0, friction * dt);
        }
        else
        {
            // Normal acceleration toward target
            vel.x = Mathf.MoveTowards(vel.x, targetSpeed, accel * dt);
        }

        // Apex max speed bonus
        if (!isGrounded && Mathf.Abs(vel.y) < apexThreshold)
        {
            targetSpeed *= apexMaxSpeedBonus;
        }

        // --- Apex Bonus (extra control near top of jump) ---
        if (!isGrounded && Mathf.Abs(vel.y) < apexThreshold)
        {
            accel *= apexBonus; // boost acceleration
        }

        vel.x = Mathf.MoveTowards(vel.x, targetSpeed, accel * dt);

        // Prevent climbing up walls when rising
        if (!isGrounded && wall != null && wall.IsTouchingWall && vel.y > 0)
        {
            // Completely block horizontal movement when rising into wall
            vel.x = 0f;
        }

        // --- Gravity ---
        float gravity = gravityScale;

        // Detect apex zone (abs vertical speed small)
        if (Mathf.Abs(vel.y) < apexThreshold)
        {
            gravity *= apexGravityMultiplier; // reduce gravity near apex
        }

        // --- Apex Vertical Boost (prevents sharp downward snap at peak) ---
        // Only lift apex when rising
        if (!isGrounded && vel.y > 0f && vel.y < 1f)
        {
            vel.y += 0.18f;
        }

        if (vel.y < 0)
            vel.y += Physics2D.gravity.y * (gravity * fallGravityMultiplier) * dt;
        else
            vel.y += Physics2D.gravity.y * gravity * dt;

        // --- Cap fall speed ---
        if (vel.y < maxFallSpeed)
            vel.y = maxFallSpeed;

        rb.linearVelocity = vel;
    }
}
