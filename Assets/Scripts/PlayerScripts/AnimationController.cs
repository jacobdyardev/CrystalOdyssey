using UnityEngine;

public class AnimationController : MonoBehaviour
{
    // References
    public SpriteRenderer spriteRenderer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    // We read state from these
    private Rigidbody2D rb;
    private PlayerInput input;
    private PlayerWall wall;
    private PlayerDash dash;
    private PlayerController pc;


    // Animation Frames
    public Sprite[] idleFrames;
    public Sprite[] runFrames;
    public Sprite[] jumpFrames;
    public Sprite[] fallFrames;
    public Sprite[] wallSlideFrames;
    public Sprite[] dashFrames;

    // Frame Rates
    public float idleFPS = 6f;
    public float runFPS = 12f;
    public float jumpFPS = 10f;
    public float fallFPS = 10f;
    public float wallSlideFPS = 8f;
    public float dashFPS = 20f;

    // Flip & facing
    public bool spriteFacesRight = true;
    public float moveFlipThreshold = 0.05f;

    private bool isGrounded;
    private bool facingRight = true;

    // Dust FX
    public ParticleSystem dashDustPrefab;   // NEW
    public Transform dashDustOrigin;        // optional, defaults to dustOrigin

    public ParticleSystem jumpDustPrefab;   // assign in Inspector
    public ParticleSystem landDustPrefab;   // assign in Inspector
    public Transform dustOrigin;           // where dust spawns (usually feet)

    private float lastFixedYVel;

    private float lastFallVelocity;

    public AudioClip landFX;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float impactVel = lastFallVelocity;

        if ((pc.groundLayer.value & (1 << collision.collider.gameObject.layer)) == 0)
            return;

        // Only trigger once per real landing
        if (pc.WasGroundedLastFrame)
            return;

        if (impactVel < -3f)
        {
            SpawnDust(landDustPrefab);
            SFXPlayer.instance.PlaySFX(landFX, 0.2f);
        }
    }

    private void FixedUpdate()
    {
        // track falling velocity before Unity zeroes it on landing
        if (rb.linearVelocity.y < 0)
        {
            lastFallVelocity = rb.linearVelocity.y;
        }
    }

    public void FixedUpdateVelocitySync()
    {
        lastFixedYVel = rb.linearVelocity.y;
    }

    private enum AnimState
    {
        Idle,
        Run,
        Jump,
        Fall,
        WallSlide,
        Dash
    }

    private AnimState currentState = AnimState.Idle;
    private int frameIndex;
    private float frameTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
        wall = GetComponent<PlayerWall>();
        dash = GetComponent<PlayerDash>();
        pc = GetComponent<PlayerController>();


        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Use groundCheck as default dust origin if none set
        if (dustOrigin == null && groundCheck != null)
            dustOrigin = groundCheck;
    }

    private void Update()
    {

        // Animations (sprite flipping and frames)
        HandleAnimation(Time.deltaTime);
    }

    private void HandleAnimation(float dt)
    {
        if (spriteRenderer == null || rb == null) return;

        // Store previous grounded state and vertical speed BEFORE updating
        bool wasGrounded = isGrounded;
        float prevYVel = rb.linearVelocity.y;

        // Update grounded state from PlayerController
        isGrounded = pc.IsGrounded;

        // Facing / Flip
        float moveX = input != null ? input.Move.x : rb.linearVelocity.x;

        if (moveX > moveFlipThreshold) facingRight = true;
        else if (moveX < -moveFlipThreshold) facingRight = false;

        bool flip = spriteFacesRight ? !facingRight : facingRight;
        spriteRenderer.flipX = flip;

        // Decide animation state
        AnimState targetState = DetermineState();

        // If changed, reset animation frames
        if (targetState != currentState)
        {
            AnimState oldState = currentState;
            currentState = targetState;
            frameIndex = 0;
            frameTimer = 0f;
            ApplyCurrentFrame();

            // Jump Dust (leaving ground)
            if ((oldState == AnimState.Idle || oldState == AnimState.Run) &&
                currentState == AnimState.Jump)
            {
                SpawnDust(jumpDustPrefab);
            }
        }

        // Advance frame timer
        Sprite[] frames = GetFramesForState(currentState);
        float fps = GetFPSForState(currentState);

        if (frames == null || frames.Length == 0 || fps <= 0f) return;

        frameTimer += dt;
        float frameDuration = 1f / fps;

        if (frameTimer >= frameDuration)
        {
            frameTimer -= frameDuration;
            frameIndex = (frameIndex + 1) % frames.Length;
            ApplyCurrentFrame();
        }
    }

    private AnimState DetermineState()
    {
        Vector2 vel = rb.linearVelocity;

        if (dash != null && dash.IsDashing && dashFrames != null && dashFrames.Length > 0)
            return AnimState.Dash;

        if (!isGrounded)
        {
            if (wall != null &&
                wall.IsTouchingWall &&
                vel.y <= 0.01f &&
                wallSlideFrames != null &&
                wallSlideFrames.Length > 0)
            {
                return AnimState.WallSlide;
            }

            if (vel.y > 0.1f && jumpFrames != null && jumpFrames.Length > 0)
                return AnimState.Jump;

            if (vel.y < -0.1f && fallFrames != null && fallFrames.Length > 0)
                return AnimState.Fall;
        }

        if (Mathf.Abs(vel.x) > 0.1f && runFrames != null && runFrames.Length > 0)
            return AnimState.Run;

        return AnimState.Idle;
    }

    private Sprite[] GetFramesForState(AnimState state)
    {
        switch (state)
        {
            case AnimState.Idle: return idleFrames;
            case AnimState.Run: return runFrames;
            case AnimState.Jump: return jumpFrames;
            case AnimState.Fall: return fallFrames;
            case AnimState.WallSlide: return wallSlideFrames;
            case AnimState.Dash: return dashFrames;
            default: return idleFrames;
        }
    }

    private float GetFPSForState(AnimState state)
    {
        switch (state)
        {
            case AnimState.Idle: return idleFPS;
            case AnimState.Run: return runFPS;
            case AnimState.Jump: return jumpFPS;
            case AnimState.Fall: return fallFPS;
            case AnimState.WallSlide: return wallSlideFPS;
            case AnimState.Dash: return dashFPS;
            default: return idleFPS;
        }
    }

    private void ApplyCurrentFrame()
    {
        Sprite[] frames = GetFramesForState(currentState);
        if (frames == null || frames.Length == 0) return;

        frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
        spriteRenderer.sprite = frames[frameIndex];
    }

    // Spawn dust helper
    private void SpawnDust(ParticleSystem prefab)
    {
        if (prefab == null || dustOrigin == null) return;

        ParticleSystem ps = Instantiate(prefab, dustOrigin.position, Quaternion.identity);
        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        ps.Play();
    }

    public void SpawnDashDust(Vector2 dashVelocity)
    {
        if (dashDustPrefab == null) return;

        // Choose spawn point
        Transform origin = dashDustOrigin != null ? dashDustOrigin : dustOrigin;
        if (origin == null) origin = transform;

        // Instantiate effect
        var ps = Instantiate(dashDustPrefab, origin.position, Quaternion.identity);

        // Rotate dust to face dash direction (horizontal only)
        if (dashVelocity.x != 0)
        {
            float angle = dashVelocity.x > 0 ? 0f : 180f;
            ps.transform.rotation = Quaternion.Euler(0, angle, 0);
        }

        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        ps.Play();
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}