using UnityEngine;
using UnityEngine.InputSystem;

public enum WallSide { None, Left, Right }

public class PlayerWall : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerJump jump;

    public float wallSlideSpeed = -3f;

    [Header("Wall Adhesion")]
    public float wallStickTime = 0.1f; // seconds

    private float wallStickTimer;

    [Header("Wall Jump Tuning")]
    public float wallJumpLockTime = 0.12f;

    public float wallJumpLockTimer;

    [Header("Wall Jump Assist")]
    public float wallCoyoteTime = 0.08f;
    public float wallJumpBufferTime = 0.1f;

    public float wallCoyoteTimer;
    public float wallJumpBufferTimer;




    public bool IsTouchingWall { get; private set; }
    public int WallDirection { get; private set; }

    private bool wasTouchingWallLastFrame;

    public WallSide lastWallJumpSide = WallSide.None;
    public WallSide currentWallSide = WallSide.None;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jump = GetComponent<PlayerJump>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            currentWallSide = WallSide.Left;

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            currentWallSide = WallSide.Right;

        if (Keyboard.current.digit0Key.wasPressedThisFrame)
            currentWallSide = WallSide.None;
    }

    private WallSide GetWallSideFromContact(ContactPoint2D contact)
    {
        // If the wall is to the left of the player, it's a left wall
        return (contact.point.x < transform.position.x)
            ? WallSide.Left
            : WallSide.Right;
    }

    public void ClearWallState()
    {
        wasTouchingWallLastFrame = IsTouchingWall;

        if (IsTouchingWall)
            wallStickTimer = wallStickTime;

        IsTouchingWall = false;
        WallDirection = 0;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if ((PlayerController.instance.groundLayer.value & (1 << collision.gameObject.layer)) == 0)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (wallJumpLockTimer > 0f)
                return;

            if (Mathf.Abs(contact.normal.x) > 0.6f && 
                contact.normal.y < 0.5f &&
                collision.collider.CompareTag("Walls"))
            {
                WallSide detectedSide = GetWallSideFromContact(contact);

                IsTouchingWall = true;
                currentWallSide = detectedSide;
                wallCoyoteTimer = wallCoyoteTime;

                // Direction is derived from side, not normals
                WallDirection = (detectedSide == WallSide.Left) ? -1 : 1;

                wallStickTimer = wallStickTime;
                jump.ResetForWall();
                return;
            }
        }
    }

    public WallSide CurrentWallSide
    {
        get
        {
            if (WallDirection == -1) return WallSide.Left;
            if (WallDirection == 1) return WallSide.Right;
            return WallSide.None;
        }
    }

    public void ApplyWallSlide(bool isGrounded)
    {
        if (isGrounded) return;

        if (!IsTouchingWall && wallStickTimer <= 0f)
            return;

        wallStickTimer -= Time.fixedDeltaTime;

        Vector2 vel = rb.linearVelocity;

        if (vel.y < wallSlideSpeed)
            vel.y = wallSlideSpeed;

        rb.linearVelocity = vel;
    }

    public void TryWallJump(PlayerJump jump, float moveSpeed)
    {
        if (wallJumpBufferTimer <= 0f)
            return;

        if (!IsTouchingWall && wallCoyoteTimer <= 0f)
            return;

        WallSide side = currentWallSide;
        if (side == WallSide.None)
            return;

        if (side == lastWallJumpSide)
            return;

        wallJumpBufferTimer = 0f;

        jump.ExecuteJump();

        Vector2 vel = rb.linearVelocity;
        vel.x = -WallDirection * moveSpeed * 1.2f;
        rb.linearVelocity = vel;

        lastWallJumpSide = side;

        wallJumpLockTimer = wallJumpLockTime;
    }
}
