using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private PlayerInput input;
    private PlayerMovement movement;
    private PlayerJump jump;
    private PlayerWall wall;
    private PlayerDash dash;

    public float moveSpeed = 6f;
    private Rigidbody2D rb;
    private float originalGravity;

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    // NEW // Require an upward-facing surface to count as grounded
    [Header("Ground Normal Filter")]
    [Range(0f, 1f)]
    public float groundNormalMin = 0.6f;

    [Header("Save / Fall Resolution")]
    public LayerMask fallResolveMask;

    private bool isGrounded;
    public bool IsGrounded => isGrounded;

    private bool wasGroundedLastFrame;
    public bool WasGroundedLastFrame => wasGroundedLastFrame;

    public static PlayerInputActions SharedActions;
    private PlayerInputActions controls;

    private AnimationController anim;

    private bool callbacksRegistered = false;

    public bool IsFrozen { get; private set; } = false;

    private Vector2 lastSafePosition;
    private Vector2 predictedFallEndPosition;

    private Collider2D col;
    private const float LAND_SKIN = 0.02f;

    // FREEZE LOGIC

    public void FreezePlayer()
    {
        IsFrozen = true;
        rb.linearVelocity = Vector2.zero;
    }

    public void UnfreezePlayer()
    {
        IsFrozen = false;
        rb.gravityScale = originalGravity;
    }

    // AWAKE

    private void Awake()
    {
        instance = this;

        input = GetComponent<PlayerInput>();
        movement = GetComponent<PlayerMovement>();
        jump = GetComponent<PlayerJump>();
        wall = GetComponent<PlayerWall>();
        dash = GetComponent<PlayerDash>();
        anim = GetComponent<AnimationController>();

        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;

        col = GetComponent<Collider2D>();

        lastSafePosition = transform.position;
        predictedFallEndPosition = transform.position;

        // Initialize save-related state
        isGrounded = true;
        lastSafePosition = transform.position;
        predictedFallEndPosition = transform.position;

        if (SharedActions == null)
        {
            SharedActions = new PlayerInputActions();

            string rebindsJson = PlayerPrefs.GetString("inputRebinds", "");
            if (!string.IsNullOrEmpty(rebindsJson))
                SharedActions.asset.LoadBindingOverridesFromJson(rebindsJson);
        }

        controls = SharedActions;
    }

    // ENABLE/DISABLE INPUT

    public void EnableGameplayInput()
    {
        controls.Player.Enable();
    }

    public void DisableGameplayInput()
    {
        controls.Player.Disable();
        input.Move = Vector2.zero;
    }

    // INPUT CALLBACKS

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        input.Move = ctx.ReadValue<Vector2>();

        if (!SpeedrunTimer.instance.HasStarted)
            SpeedrunTimer.instance.StartTimer();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        input.Move = Vector2.zero;
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        jump.BufferJump(true);
        wall.wallJumpBufferTimer = wall.wallJumpBufferTime;
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        if (rb != null && rb.linearVelocity.y > 0)
        {
            Vector2 vel = rb.linearVelocity;
            vel.y *= 0.5f;
            rb.linearVelocity = vel;
        }
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsPaused)
            return;

        if (rb != null)
            dash.TryStartDash(input.Move);
    }

    // INPUT REGISTERING

    private void OnEnable()
    {
        if (!PauseMenu.IsPaused)
            EnableGameplayInput();

        if (!callbacksRegistered)
        {
            controls.Player.Move.performed += OnMovePerformed;
            controls.Player.Move.canceled += OnMoveCanceled;

            controls.Player.Jump.performed += OnJumpPerformed;
            controls.Player.Jump.canceled += OnJumpCanceled;

            controls.Player.Dash.performed += OnDashPerformed;

            callbacksRegistered = true;
        }
    }

    private void OnDisable()
    {
        if (callbacksRegistered)
        {
            controls.Player.Move.performed -= OnMovePerformed;
            controls.Player.Move.canceled -= OnMoveCanceled;

            controls.Player.Jump.performed -= OnJumpPerformed;
            controls.Player.Jump.canceled -= OnJumpCanceled;

            controls.Player.Dash.performed -= OnDashPerformed;

            callbacksRegistered = false;
        }
    }

    public Vector2 GetVelocity() =>
        rb != null ? rb.linearVelocity : Vector2.zero;

    public void ResolveQuitOutcome(out Vector2 position, out bool asDeath)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            1000f,
            fallResolveMask
        );

        if (!hit.collider || hit.collider.isTrigger ||
            hit.collider.gameObject.layer == LayerMask.NameToLayer("DeathZone"))
        {
            asDeath = true;
            position = transform.position;
            return;
        }

        float yOffset = col != null ? col.bounds.extents.y : 0f;

        position = new Vector2(
            transform.position.x,
            hit.point.y + yOffset + 0.02f
        );

        asDeath = false;
    }

    // FALL RESOLUTION

    private void ResolveDeath()
    {
        PlayerRespawn respawn = GetComponent<PlayerRespawn>();

        if (respawn != null)
            predictedFallEndPosition = respawn.spawnPoint;
        else
            predictedFallEndPosition = lastSafePosition;
    }

    private void PredictFallOutcome()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            1000f,
            fallResolveMask
        );

        if (!hit.collider)
        {
            ResolveDeath();
            return;
        }

        if (hit.collider.isTrigger)
        {
            ResolveDeath();
            return;
        }

        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("DeathZone"))
        {
            ResolveDeath();
            return;
        }

        float yOffset = col != null ? col.bounds.extents.y : 0f;

        predictedFallEndPosition = new Vector2(
            transform.position.x,
            hit.point.y + yOffset + 0.02f
        );
    }

    // FIXED UPDATE

    private void FixedUpdate()
    {
        if (IsFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // HARDCORE TIMER SAFETY NET
        if (!SpeedrunTimer.instance.HasStarted &&
            !PauseMenu.IsPaused &&
            !IsFrozen &&
            input.Move.sqrMagnitude > 0.01f)
        {
            SpeedrunTimer.instance.StartTimer();
        }

        anim.FixedUpdateVelocitySync();

        // Ground check FIRST
        wasGroundedLastFrame = isGrounded;

        // CHANGED // OverlapCircle alone is not enough for "ground" on corner tiles
        bool overlapGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!overlapGround)
        {
            isGrounded = false;
        }
        else
        {
            // CHANGED // Confirm we're standing on an upward-facing surface
            float rayLen = groundCheckRadius + 0.05f;
            RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, rayLen, groundLayer);

            isGrounded = (hit.collider != null && hit.normal.y >= groundNormalMin);
        }

        // Track last safe position
        if (isGrounded)
        {
            lastSafePosition = transform.position;
        }

        // Instant fall start the moment we leave ground
        if (wasGroundedLastFrame && !isGrounded)
        {
            PredictFallOutcome();
        }

        // SAFE JUMP RESET ON LANDING
        if (isGrounded && !wasGroundedLastFrame)
        {
            jump.HardReset();
        }

        if (isGrounded)
            wall.lastWallJumpSide = WallSide.None;

        if (isGrounded)
            dash.ResetDashOnGround();

        movement.ApplyMovement(Time.fixedDeltaTime, isGrounded, input.Move);

        jump.UpdateTimers(isGrounded, Time.fixedDeltaTime);

        // NORMAL JUMP
        if (isGrounded && input.JumpPressed && jump.CanJump)
        {
            jump.ExecuteJump();
            anim.FixedUpdateVelocitySync();
            return;
        }

        if (wall.wallJumpLockTimer > 0f)
        {
            wall.wallJumpLockTimer -= Time.fixedDeltaTime;
        }

        if (wall.wallCoyoteTimer > 0f)
            wall.wallCoyoteTimer -= Time.fixedDeltaTime;

        if (wall.wallJumpBufferTimer > 0f)
            wall.wallJumpBufferTimer -= Time.fixedDeltaTime;

        // WALL JUMP
        if (!isGrounded && jump.CanJump)
        {
            wall.TryWallJump(jump, moveSpeed);
        }

        // WALL SLIDE
        wall.ApplyWallSlide(isGrounded);

        // COYOTE JUMP
        if (!isGrounded &&
            !wall.IsTouchingWall &&
            input.JumpPressed &&
            jump.CanJump)
        {
            jump.ExecuteJump();
            anim.FixedUpdateVelocitySync();
            return;
        }

        // DASH
        dash.TickDash(Time.fixedDeltaTime);
        if (dash.IsDashing)
        {
            anim.FixedUpdateVelocitySync();
            return;
        }

        wall.ClearWallState();

        anim.FixedUpdateVelocitySync();

        input.ResetInputFlags();
    }
}
