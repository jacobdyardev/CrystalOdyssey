using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    private Rigidbody2D rb;

    public AudioClip jumpSFX;

    // Jump settings
    public float jumpForce = 12f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    // Timers
    private float coyoteTimer;
    private float jumpBufferTimer;

    private bool jumpConsumed = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void UpdateTimers(bool isGrounded, float dt)
    {
        // Grounded full reset
        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
            jumpConsumed = false;

            // If grounded, buffer remains valid
        }
        else
        {
            coyoteTimer -= dt;
        }

        // Buffer always counts down
        jumpBufferTimer -= dt;
    }

    public void BufferJump(bool pressed)
    {
        if (pressed)
            jumpBufferTimer = jumpBufferTime;
    }

    public bool CanJump => !jumpConsumed && jumpBufferTimer > 0f && coyoteTimer > 0f;

    public void ExecuteJump()
    {
        if (jumpConsumed)
            return;

        // Apply jump velocity
        Vector2 vel = rb.linearVelocity;
        vel.y = jumpForce;
        rb.linearVelocity = vel;

        jumpConsumed = true;
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;

        if (jumpSFX != null)
            SFXPlayer.instance.PlaySFX(jumpSFX, 0.15f);
    }

    public void ResetForWall()
    {
        jumpConsumed = false;
        coyoteTimer = coyoteTime;
    }

    // Ensures jump works after scene reposition or large falls
    public void HardReset()
    {
        jumpConsumed = false;
        coyoteTimer = coyoteTime;
        jumpBufferTimer = 0f;
    }
}
