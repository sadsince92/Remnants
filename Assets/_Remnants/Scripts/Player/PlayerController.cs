using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    #region Death Settings
    private bool isDead = false;
    #endregion

    #region Movement Settings
    // -- MOVEMENT -- //
    [SerializeField] private float moveSpeed = 5f;
    private float moveInput;
    #endregion

    #region Jump Settings
    // -- JUMP -- //
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float fallGravityMultiplier = 1.5f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter;
    private bool jumpCutRequested;
    private float baseGravity;
    private float jumpBufferCounter;
    #endregion

    #region Jump Effect Settings
    [SerializeField] private GameObject jumpDustPrefab;
    [SerializeField] private Vector2 jumpDustOffset = new Vector2(0.15f, -0.5f);

    [SerializeField] private GameObject doubleJumpDustPrefab;
    [SerializeField] private Vector2 doubleJumpDustOffset = new Vector2(0.25f, -0.5f);
    #endregion

    #region Double Jump
    // -- DOUBLE JUMP -- //
    [SerializeField] private bool hasDoubleJump = false;
    private int jumpsRemaining;
    #endregion

    #region Dash Settings
    // -- DASH -- // 
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private GameObject dashDustPrefab;
    [SerializeField] private Vector2 dashDustOffset = new Vector2(0f, -0.5f);
    [SerializeField] private float groundDashCooldown = 0.5f;
    private bool isDashing;
    private bool airDashAvailable = true;
    private float dashTimer;
    private float dashDirection;
    private float groundDashCooldownTimer;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip doubleJumpSound;
    [SerializeField] private AudioClip groundDashSound;
    [SerializeField] private AudioClip airDashSound;

    [SerializeField] private float jumpVolume = 1f;
    [SerializeField] private float doubleJumpVolume = 1f;
    [SerializeField] private float groundDashVolume = 1f;
    [SerializeField] private float airDashVolume = 1f;
    #endregion

    #region Knockback Settings
    // -- KNOCKBACK -- //
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackDuration = 0.2f;
    private bool isKnockedBack;
    private float knockbackTimer;
    #endregion

    #region Attack Settings
    // -- ATTACK -- //
    [SerializeField] private float comboWindow = 0.4f;
    private bool isAttacking;
    private bool attackBuffered;
    private int currentAttack;
    private float comboTimer;
    private bool attackCanDashCancel;
    #endregion

    #region Block Settings
    private bool isBlocking;
    public bool IsBlocking => isBlocking;
    #endregion

    #region Aerial Attack Settings
    private bool airAttackAvailable;
    private bool airAttackRewardGranted;
    private int restoredJumpCharges;
    [SerializeField] private GameObject airJumpResetPrefab;
    [SerializeField] private Vector2 airJumpResetOffset = Vector2.zero;
    #endregion

    #region Ground Check Settings
    // -- GROUND CHECK -- //
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    private bool isGrounded;
    #endregion

    #region Component References
    // -- CHARACTER COMPONENTS -- //
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private CapsuleCollider2D col;
    [SerializeField] private AttackHitbox attackHitbox;
    [SerializeField] private AirJumpOutline airJumpOutline;
    #endregion

    #region Interaction Settings
    public bool CanInteract =>
        isGrounded &&
        !isDead &&
        !isDashing &&
        !isAttacking &&
        !isKnockedBack &&
        !anim.GetBool("isHurt") &&
        Mathf.Abs(rb.linearVelocityY) <= 0.1f &&
        jumpBufferCounter <= 0f;
    #endregion

    #region Upgrade Settings
    private bool hasDustGlow = false;

    public bool HasDustGlow => hasDustGlow;

    public void UnlockDustGlow()
    {
        hasDustGlow = true;
    }

    private void ApplyDustGlow(GameObject dust)
    {
        Transform dustGlow = dust.transform.Find("DustGlow");

        if (dustGlow != null)
        {
            dustGlow.gameObject.SetActive(hasDustGlow);
        }
    }
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        col = GetComponent<CapsuleCollider2D>();

        baseGravity = rb.gravityScale;
        jumpsRemaining = hasDoubleJump ? 2 : 1;
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (Time.timeScale == 0f)
        {
            if (HitStop.Instance != null && HitStop.Instance.IsFrozen)
            {
                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    jumpBufferCounter = jumpBufferTime;
                }

                if (Keyboard.current.spaceKey.wasReleasedThisFrame)
                {
                    jumpCutRequested = true;
                }
            }

            return;
        }

        // Keep the ground dash cooldown running during blocking.
        if (groundDashCooldownTimer > 0f)
        {
            groundDashCooldownTimer -= Time.deltaTime;
        }

        // Hold Left Ctrl to block while grounded.
        isBlocking = Keyboard.current.leftCtrlKey.isPressed &&
                     isGrounded &&
                     !isDashing &&
                     !isAttacking &&
                     !isKnockedBack &&
                     !anim.GetBool("isHurt");

        anim.SetBool("isBlocking", isBlocking);

        if (isBlocking)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                sr.flipX = true;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                sr.flipX = false;
            }

            UpdateAttackHitboxDirection();

            moveInput = 0f;
            jumpBufferCounter = 0f;
            jumpCutRequested = false;

            UpdateAnimation();
            return;
        }

        moveInput = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput = -1f;
            //Debug.Log("Moving Left");
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput = 1f;
            //Debug.Log("Moving Right");
        }

        if (!isDashing)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            if (Keyboard.current.spaceKey.wasReleasedThisFrame)
            {
                jumpCutRequested = true;
            }
        }
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !isDashing && !isKnockedBack && !anim.GetBool("isHurt") && (!isAttacking || attackCanDashCancel))
            {
            if (isGrounded && groundDashCooldownTimer <= 0f)
            {
                StartDash();
            }
            else if (!isGrounded && airDashAvailable)
            {
                StartDash();
            }
        }
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
            {
                EndDash();
            }
        }
        // Attack Input
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!isDashing && !isKnockedBack && !anim.GetBool("isHurt"))
            {
                if (isGrounded)
                {
                    if (isAttacking)
                    {
                        // Queue Attack 2 while Attack 1 is playing
                        if (currentAttack == 1)
                        {
                            attackBuffered = true;
                            anim.SetBool("comboQueued", true);
                        }
                    }
                    else
                    {
                        StartAttack();
                    }
                }
                else if (!isAttacking && airAttackAvailable)
                {
                    StartAirAttack();
                }
            }
        }
        FlipSprite();

        UpdateAnimation();

        // Preserve buffered jump input during an aerial attack
        if (!(isAttacking && currentAttack == 3))
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

        CheckGrounded();

        // Blocking is a grounded stance, so release it if Angie falls.
        if (isBlocking && !isGrounded)
        {
            isBlocking = false;
            anim.SetBool("isBlocking", false);
        }

        // Cancel ground attacks if Angie becomes airborne
        if (isAttacking && currentAttack != 3 && !isGrounded)
        {
            CancelAttack();
        }

        // Cancel aerial attacks if Angie lands
        if (isAttacking && currentAttack == 3 && isGrounded)
        {
            CancelAttack();
        }

        // Coyote Time
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.fixedDeltaTime;

            // Once coyote time expires, the first jump is no longer available.
            if (coyoteTimeCounter <= 0f && rb.linearVelocityY <= 0f)
            {
                if (hasDoubleJump && jumpsRemaining == 2)
                {
                    jumpsRemaining = 1;
                }
                else if (!hasDoubleJump && jumpsRemaining == 1)
                {
                    jumpsRemaining = 0;
                }
            }
        }

        if (isKnockedBack)
        {
            knockbackTimer -= Time.fixedDeltaTime;

            if (knockbackTimer <= 0f)
            {
                isKnockedBack = false;
            }
            else
            {
                ApplyFallGravity();
                return;
            }
        }

        if (isDashing)
        {
            rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
            return;
        }

        if (isAttacking)
        {
            if (currentAttack == 3)
            {
                // Maintain aerial attack suspension
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0f;
            }
            else
            {
                // Maintain ground attack behaviour
                rb.linearVelocityX = 0f;
                ApplyFallGravity();
            }

            return;
        }

        if (isBlocking && isGrounded)
        {
            rb.linearVelocityX = 0f;
            ApplyFallGravity();
            return;
        }

        rb.linearVelocityX = moveInput * moveSpeed;

        if (jumpBufferCounter > 0f)
        {
            if (coyoteTimeCounter > 0f && jumpsRemaining > 0)
            {
                Jump();
                SpawnJumpDust();

                jumpsRemaining--;
                jumpBufferCounter = 0f;
                coyoteTimeCounter = 0f;

                if (SoundEffectManager.Instance != null)
                {
                    SoundEffectManager.Instance.PlaySound(jumpSound, jumpVolume);
                }
            }
            else if ((hasDoubleJump && jumpsRemaining > 0) ||
                     restoredJumpCharges > 0)
            {
                Jump();
                SpawnDoubleJumpDust();

                if (restoredJumpCharges > 0)
                {
                    restoredJumpCharges--;
                }
                else
                {
                    jumpsRemaining--;
                }

                jumpBufferCounter = 0f;
                coyoteTimeCounter = 0f;

                if (SoundEffectManager.Instance != null)
                {
                    SoundEffectManager.Instance.PlaySound(
                        doubleJumpSound, doubleJumpVolume);
                }
            }
        }
        if (jumpCutRequested)
        {
            JumpCut();
            jumpCutRequested = false;
        }

        ApplyFallGravity();
    }

    private void FlipSprite()
    {
        // Prevent Angie from changing directions while mid attack
        if (isDashing || isAttacking) return;

        if (moveInput < 0f)
        {
            sr.flipX = true;
        }
        else if (moveInput > 0f)
        {
            sr.flipX = false;
        }

        // Update attack hitbox direction
        UpdateAttackHitboxDirection();
    }

    private void UpdateAttackHitboxDirection()
    {
        Vector3 hitboxPosition = attackHitbox.transform.localPosition;

        hitboxPosition.x = Mathf.Abs(hitboxPosition.x) *
            (sr.flipX ? -1f : 1f);

        attackHitbox.transform.localPosition = hitboxPosition;
    }

    private void UpdateAnimation()
    {
        anim.SetBool("isMoving", moveInput != 0f && !isAttacking);
        anim.SetBool("isGrounded", isGrounded);
    }

    private void StartAttack()
    {
        isAttacking = true;
        attackCanDashCancel = false;

        if (currentAttack == 1 && comboTimer > 0f)
        {
            // Continue the combo with Attack 2
            currentAttack = 2;
            comboTimer = 0f;
            attackBuffered = false;

            attackHitbox.ConfigureAttack(2);

            anim.SetBool("comboQueued", false);
            anim.SetTrigger("attack2");
        }
        else
        {
            // Start a fresh combo with Attack 1
            currentAttack = 1;
            comboTimer = 0f;
            attackBuffered = false;

            attackHitbox.ConfigureAttack(1);

            anim.SetBool("comboQueued", false);
            anim.SetTrigger("attack1");
        }
    }

    private void StartAirAttack()
    {
        // Prevent aerial suspension too close to the ground
        if (isGrounded || Physics2D.OverlapBox(
            new Vector2(col.bounds.center.x,
                col.bounds.min.y - groundCheckDistance / 2f),
            new Vector2(col.bounds.size.x * 0.9f,
                groundCheckDistance),
            0f, groundLayer) != null)
        {
            return;
        }

        isAttacking = true;
        currentAttack = 3;

        airAttackAvailable = false;
        airAttackRewardGranted = false;

        attackBuffered = false;
        attackCanDashCancel = false;
        comboTimer = 0f;

        // Suspend Angie in midair
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        attackHitbox.ConfigureAttack(3);

        anim.SetBool("comboQueued", false);
        anim.SetBool("isAirAttacking", true);
        anim.SetTrigger("attack3");
    }

    public void RestoreAirJump()
    {
        if (isDead || !isAttacking || currentAttack != 3 ||
            airAttackRewardGranted || isGrounded)
        {
            return;
        }

        airAttackRewardGranted = true;
        restoredJumpCharges = 1;

        if (airJumpOutline != null)
        {
            airJumpOutline.PlayOutline();
        }

        if (airJumpResetPrefab != null)
        {
            Vector3 effectPosition = transform.position +
                (Vector3)airJumpResetOffset;

            Instantiate(airJumpResetPrefab,
                effectPosition, Quaternion.identity);
        }

        if (HitStop.Instance != null)
        {
            HitStop.Instance.Freeze();
        }
    }

    public void EnableAttackHitbox()
    {
        if (isDead)
        {
            return;
        }

        attackHitbox.EnableHitbox();
    }

    public void DisableAttackHitbox()
    {
        attackHitbox.DisableHitbox();
    }

    public void EndAttack()
    {
        attackHitbox.DisableHitbox();
        attackCanDashCancel = false;

        // Restore gravity after an aerial attack
        if (currentAttack == 3)
        {
            rb.gravityScale = baseGravity;
            anim.SetBool("isAirAttacking", false);
        }

        if (currentAttack == 1 && attackBuffered)
        {
            attackBuffered = false;
            currentAttack = 2;
            comboTimer = 0f;
            return;
        }

        if (currentAttack == 1)
        {
            comboTimer = comboWindow;
        }
        else
        {
            comboTimer = 0f;
            currentAttack = 0;
            anim.SetBool("comboQueued", false);
        }

        isAttacking = false;
    }

    public void BeginAttack2()
    {
        if (isDead)
        {
            return;
        }

        attackCanDashCancel = false;
        attackHitbox.ConfigureAttack(2);
    }

    public void EnableDashCancel()
    {
        attackCanDashCancel = true;
    }

    private void CancelAttack()
    {
        attackHitbox.DisableHitbox();

        // Restore gravity if an aerial attack is interrupted
        if (currentAttack == 3)
        {
            rb.gravityScale = baseGravity;
            anim.SetBool("isAirAttacking", false);
        }

        isAttacking = false;
        attackBuffered = false;
        currentAttack = 0;
        comboTimer = 0f;
        attackCanDashCancel = false;

        anim.SetBool("comboQueued", false);
        anim.ResetTrigger("attack1");
        anim.ResetTrigger("attack2");
        anim.ResetTrigger("attack3");
    }

    private void CheckGrounded()
    {
        bool wasGrounded = isGrounded;

        Bounds bounds = col.bounds;

        Vector2 boxCenter = new Vector2(bounds.center.x, bounds.min.y - groundCheckDistance / 2f);
        Vector2 boxSize = new Vector2(bounds.size.x * 0.9f, groundCheckDistance);

        isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer) != null && rb.linearVelocityY <= 0.1f;

        if (isGrounded && rb.linearVelocityY <= 0f)
        {
            airDashAvailable = true;
            airAttackAvailable = false;
            restoredJumpCharges = 0;

            if (hasDoubleJump)
            {
                jumpsRemaining = 2;
            }
            else
            {
                jumpsRemaining = 1;
            }
        }

    }

    private void Jump()
    {
        rb.linearVelocityY = jumpForce;

        // Only shorten the new jump if Space is no longer held
        jumpCutRequested = !Keyboard.current.spaceKey.isPressed;

        airAttackAvailable = true;
    }

    private void SpawnJumpDust()
    {
        if (jumpDustPrefab == null)
        {
            return;
        }

        // Left dust effect
        Vector3 leftPosition = transform.position +
            new Vector3(-jumpDustOffset.x, jumpDustOffset.y, 0f);

        GameObject leftDust = Instantiate(
            jumpDustPrefab, leftPosition, Quaternion.identity);

        leftDust.GetComponent<SpriteRenderer>().flipX = false;

        // Right dust effect
        Vector3 rightPosition = transform.position +
            new Vector3(jumpDustOffset.x, jumpDustOffset.y, 0f);

        GameObject rightDust = Instantiate(
            jumpDustPrefab, rightPosition, Quaternion.identity);

        rightDust.GetComponent<SpriteRenderer>().flipX = true;

        ApplyDustGlow(leftDust);
        ApplyDustGlow(rightDust);
    }

    private void SpawnDoubleJumpDust()
    {
        if (doubleJumpDustPrefab == null)
        {
            return;
        }

        // Left dust effect
        Vector3 leftPosition = transform.position +
            new Vector3(-doubleJumpDustOffset.x, doubleJumpDustOffset.y, 0f);

        GameObject leftDust = Instantiate(
            doubleJumpDustPrefab, leftPosition, Quaternion.identity);

        leftDust.GetComponent<SpriteRenderer>().flipX = false;

        // Right dust effect
        Vector3 rightPosition = transform.position +
            new Vector3(doubleJumpDustOffset.x, doubleJumpDustOffset.y, 0f);

        GameObject rightDust = Instantiate(
            doubleJumpDustPrefab, rightPosition, Quaternion.identity);

        rightDust.GetComponent<SpriteRenderer>().flipX = true;

        ApplyDustGlow(leftDust);
        ApplyDustGlow(rightDust);
    }

    private void JumpCut()
    {
        if (rb.linearVelocityY > 0f)
        {
            rb.linearVelocityY *= jumpCutMultiplier;
        }
        //Debug.Log("Jump Cut Activated!");
    }

    private void StartDash()
    {
        attackHitbox.DisableHitbox();

        if (isAttacking)
        {
            CancelAttack();
        }

        isDashing = true;

        if (isGrounded)
        {
            groundDashCooldownTimer = groundDashCooldown;

            if (SoundEffectManager.Instance != null)
            {
                SoundEffectManager.Instance.PlaySound(groundDashSound, groundDashVolume);
            }
        }
        else
        {
            airDashAvailable = false;

            if (SoundEffectManager.Instance != null)
            {
                SoundEffectManager.Instance.PlaySound(airDashSound, airDashVolume);
            }
        }

        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;
        jumpCutRequested = false;

        dashTimer = dashDuration;

        dashDirection = sr.flipX ? -1f : 1f;

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);

        anim.SetBool("isDashing", true);

        Vector3 dustPosition = transform.position + new Vector3(-dashDirection * dashDustOffset.x, dashDustOffset.y, 0f);
        GameObject dust = Instantiate(dashDustPrefab, dustPosition, Quaternion.identity);
        dust.GetComponent<SpriteRenderer>().flipX = dashDirection < 0f;

        ApplyDustGlow(dust);
    }

    private void EndDash()
    {
        isDashing = false;
        //Debug.Log("Dash ended!");
        rb.gravityScale = baseGravity;
        rb.linearVelocityX = 0f;

        anim.SetBool("isDashing", false);
    }

    public bool CanBlockDamage(Vector2 damageSourcePosition)
    {
        if (!isBlocking)
        {
            return false;
        }

        bool damageFromLeft = damageSourcePosition.x < transform.position.x;
        bool damageFromRight = damageSourcePosition.x > transform.position.x;

        return (sr.flipX && damageFromLeft) ||
               (!sr.flipX && damageFromRight);
    }

    public void ApplyKnockback(Vector2 damageSourcePosition, bool blocked)
    {
        if (isDead)
        {
            return;
        }

        // Which side of the enemy Angie is on
        float knockbackDirection;

        if (isDashing)
        {
            knockbackDirection = -dashDirection;
        }
        else
        {
            knockbackDirection = transform.position.x < damageSourcePosition.x ? -1f : 1f;
        }
        if (isDashing)
        {
            EndDash();
        }
        if (isAttacking)
        {
            CancelAttack();
        }

        isKnockedBack = true;
        knockbackTimer = knockbackDuration;

        // Clear pending jumps
        jumpBufferCounter = 0f;
        jumpCutRequested = false;

        // Apply horizontal knockback without pushing Angie upwards
        float appliedKnockbackForce = blocked ? knockbackForce * 0.5f : knockbackForce;
        rb.linearVelocity = new Vector2(knockbackDirection * appliedKnockbackForce, Mathf.Min(rb.linearVelocityY, 0f));

        isBlocking = false;
        anim.SetBool("isBlocking", false);
    }

    public void HandleDeath()
    {
        isDead = true;

        isBlocking = false;
        anim.SetBool("isBlocking", false);

        CancelAttack();

        if (isDashing)
        {
            EndDash();
        }

        isKnockedBack = false;
        moveInput = 0f;
        jumpBufferCounter = 0f;
        jumpCutRequested = false;

        rb.gravityScale = baseGravity;
        rb.linearVelocity = Vector2.zero;

        anim.SetBool("isMoving", false);
    }

    private void ApplyFallGravity()
    {
        if (!isGrounded && rb.linearVelocityY < 0f)
        {
            rb.gravityScale = baseGravity * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    public void UnlockDoubleJump()
    {
        if (hasDoubleJump)
        {
            return;
        }

        hasDoubleJump = true;

        if (isGrounded)
        {
            jumpsRemaining = 2;
        }
        else
        {
            jumpsRemaining = Mathf.Max(jumpsRemaining, 1);
        }
    }
}

