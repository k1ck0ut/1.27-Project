using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float acceleration = 13f;
    public float jumpForce = 15f;
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.15f;
    public float crouchSpeed = 7f;
    public float attackCooldown = 1f;
    public float attackRange = 0.5f;
    public int maxHealth = 5;
    public int attackDamage = 1;
    public float bhopSpeedIncrease = 1.5f;
    public float maxBhopSpeed = 10f;
    public float bhopSmoothReturnSpeed = 3f;
    public float bhopForceMultiplier = 1.1f;
    public float dashForce = 20f;
    public float dashCooldown = 1.5f;

    public TrailRenderer dashTrail;
    public LayerMask groundLayer;
    public Transform attackPoint;
    public LayerMask enemyLayers;

    private Rigidbody2D rb;
    private Animator animator;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;

    private InputSystem_Actions inputActions;

    private Vector2 moveInput;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool jumpPressed;
    private int jumpCount;
    private int maxJumps = 2;
    private float originalScaleX;

    private bool attackPressed;
    private bool isCrouching;

    private float lastAttackTime = Mathf.NegativeInfinity;
    private int currentHealth;
    private bool isDead = false;
    private bool isInvincible = false;

    private float invincibilityDuration = 0.4f;
    private float regenTimer = 0f;
    private float regenCooldown = 30f;

    private float dashCooldownTimer = 0f;
    private bool canDash = true;
    private bool hasAirDashed = false;
    private bool isDashing = false;
    public bool canBhop;

    private bool holdingJump = false;
    private bool wasGroundedLastFrame = false;

    private float currentMoveSpeed;
    private float baseMoveSpeed;

    private const string PLAYER_COLOR_KEY = "PlayerColor";

    private int baseMaxHealth;
    private int baseAttackDamage;

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public void IncreaseMaxHealth(int amount, bool healToFull)
    {
        maxHealth += amount;
        if (maxHealth < 1)
            maxHealth = 1;
        if (healToFull || currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    public void ApplyPersistentUpgrades()
    {
        int damageLevel = PlayerPrefs.GetInt("DamageLevel", 0);
        int healthLevel = PlayerPrefs.GetInt("HealthLevel", 0);

        maxHealth = baseMaxHealth + healthLevel;
        currentHealth = maxHealth;
        attackDamage = baseAttackDamage + damageLevel;
    }

    public void HealToFull()
    {
        currentHealth = maxHealth;
    }


    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        inputActions = new InputSystem_Actions();

        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += _ => moveInput = Vector2.zero;
        inputActions.Player.Jump.performed += _ => { jumpPressed = true; holdingJump = true; };
        inputActions.Player.Jump.canceled += _ => holdingJump = false;
        inputActions.Player.Attack.performed += _ => attackPressed = true;
        inputActions.Player.Crouch.started += _ => StartCrouch();
        inputActions.Player.Crouch.canceled += _ => StopCrouch();
    }

    void OnEnable() => inputActions.Player.Enable();
    void OnDisable() => inputActions.Player.Disable();

    void Start()
    {
        baseMoveSpeed = moveSpeed;
        currentMoveSpeed = baseMoveSpeed;

        baseMaxHealth = maxHealth;
        baseAttackDamage = attackDamage;
        ApplyPersistentUpgrades();

        originalScaleX = transform.localScale.x;
        if (dashTrail != null) dashTrail.emitting = false;

        if (PlayerPrefs.HasKey(PLAYER_COLOR_KEY))
        {
            string colourString = PlayerPrefs.GetString(PLAYER_COLOR_KEY);
            if (!string.IsNullOrEmpty(colourString))
            {
                if (!colourString.StartsWith("#"))
                    colourString = "#" + colourString;

                Color savedColour;
                if (ColorUtility.TryParseHtmlString(colourString, out savedColour))
                {
                    spriteRenderer.color = savedColour;
                }
            }
        }
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = CheckGrounded();

        if (isGrounded && !wasGroundedLastFrame && holdingJump && Mathf.Abs(moveInput.x) > 0.1f)
        {
            currentMoveSpeed = Mathf.Min(currentMoveSpeed * bhopForceMultiplier, maxBhopSpeed);
        }

        wasGroundedLastFrame = isGrounded;

        if (holdingJump && isGrounded && jumpBufferCounter <= 0f)
        {
            jumpPressed = true;
        }

        if (isGrounded)
        {
            hasAirDashed = false;
            if (dashCooldownTimer > 0f)
            {
                dashCooldownTimer -= Time.deltaTime;
                if (dashCooldownTimer <= 0f)
                {
                    canDash = true;
                    dashCooldownTimer = 0f;
                }
            }
        }
        else
        {
            if (dashCooldownTimer > 0f)
            {
                dashCooldownTimer -= Time.deltaTime;
                if (dashCooldownTimer <= 0f)
                {
                    canDash = true;
                    dashCooldownTimer = 0f;
                }
            }
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            hasAirDashed = false;
            if (jumpCount > 0) jumpCount = 0;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpPressed)
        {
            jumpBufferCounter = jumpBufferTime;
            jumpPressed = false;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f)
        {
            bool canJumpFromGround = isGrounded || coyoteTimeCounter > 0f;
            bool canDoubleJump = !isGrounded && jumpCount < maxJumps - 1;

            if (canJumpFromGround || canDoubleJump)
            {
                Jump();
                jumpBufferCounter = 0f;
            }
        }

        if (attackPressed && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
            attackPressed = false;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && canDash)
        {
            PerformDash();
        }

        Flip();
        HandleAnimations();

        float targetSpeed = isCrouching ? crouchSpeed : baseMoveSpeed;
        currentMoveSpeed = Mathf.Lerp(currentMoveSpeed, targetSpeed, Time.deltaTime * bhopSmoothReturnSpeed);

        regenTimer += Time.deltaTime;
        if (regenTimer >= regenCooldown && currentHealth < maxHealth && !isDead)
        {
            regenTimer = 0f;
            currentHealth++;
        }
    }

    void FixedUpdate()
    {
        if (isDead || isDashing) return;

        float baseSpeed = isCrouching ? crouchSpeed : currentMoveSpeed;
        float moveDir = moveInput.x;
        float targetSpeed = moveDir * currentMoveSpeed;
        float speedDiff = targetSpeed - rb.linearVelocity.x;
        float movement = Mathf.Sign(speedDiff) * Mathf.Abs(speedDiff) * acceleration;

        rb.AddForce(Vector2.right * movement, ForceMode2D.Force);

        if (holdingJump && isGrounded && Mathf.Abs(rb.linearVelocity.x) > baseSpeed * 0.8f)
        {
            rb.AddForce(Vector2.right * moveDir * 5f, ForceMode2D.Force);
        }

        if (isGrounded && canBhop && Mathf.Abs(rb.linearVelocity.x) > baseSpeed + 0.1f)
        {
            currentMoveSpeed = Mathf.Min(currentMoveSpeed * bhopForceMultiplier, maxBhopSpeed);
        }

        if (!holdingJump || Mathf.Abs(moveInput.x) < 0.1f || !isGrounded)
        {
            currentMoveSpeed = Mathf.Lerp(currentMoveSpeed, baseSpeed, Time.fixedDeltaTime * bhopSmoothReturnSpeed);
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (!isGrounded && coyoteTimeCounter <= 0f)
            jumpCount++;

        coyoteTimeCounter = 0f;

        if (animator != null)
            animator.SetTrigger("JumpTrigger");
    }

    void DisableInvincibility()
    {
        isInvincible = false;
    }

    void PerformDash()
    {
        Invoke(nameof(DisableInvincibility), invincibilityDuration);
        isInvincible = true;

        if (!canDash) return;
        if (!isGrounded && hasAirDashed) return;

        isDashing = true;
        canDash = false;

        if (!isGrounded)
        {
            hasAirDashed = true;
        }

        dashCooldownTimer = dashCooldown;

        Vector2 dashDir = new Vector2(
            moveInput.x != 0 ? Mathf.Sign(moveInput.x) : Mathf.Sign(rb.linearVelocity.x),
            0f
        ).normalized;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dashDir * dashForce, ForceMode2D.Impulse);

        if (dashTrail != null)
        {
            dashTrail.emitting = true;
            Invoke(nameof(StopDashTrail), 0.2f);
        }

        Invoke(nameof(EndDash), 0.15f);
    }

    void EndDash()
    {
        isDashing = false;
    }

    void StopDashTrail()
    {
        if (dashTrail != null)
            dashTrail.emitting = false;
    }

    public void SetPlayerColour(Color newColour)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = newColour;

        string colourString = ColorUtility.ToHtmlStringRGBA(newColour);
        PlayerPrefs.SetString(PLAYER_COLOR_KEY, colourString);
        PlayerPrefs.Save();
    }

    void Attack()
    {
        if (isDead) return;

        if (animator != null)
            animator.SetTrigger("Use");

        Collider2D[] hitEnemies =
            Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(attackDamage);
            }
        }
    }

    void Flip()
    {
        if (moveInput.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(moveInput.x) * Mathf.Abs(originalScaleX);
            transform.localScale = scale;
        }
    }

    void HandleAnimations()
    {
        if (animator == null) return;

        animator.SetFloat("Run", Mathf.Abs(moveInput.x));
        animator.SetBool("Grounded", isGrounded);
        animator.SetFloat("VertVel", rb.linearVelocity.y);
        animator.SetBool("Crouch", isCrouching);
    }

    void StartCrouch()
    {
        isCrouching = true;
        animator.SetBool("Crouch", true);
    }

    void StopCrouch()
    {
        isCrouching = false;
        animator.SetBool("Crouch", false);
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        inputActions.Player.Disable();

        if (animator != null)
            animator.SetTrigger("Death");

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        Timer.instance?.StopTimer();
        GameOverUI.instance?.Show();
    }

    void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmosSelected()
    {
        if (boxCollider != null)
        {
            Vector2 origin = new Vector2(
                transform.position.x,
                transform.position.y - boxCollider.bounds.extents.y - 0.05f
            );

            Vector2 size = new Vector2(boxCollider.bounds.size.x * 0.8f, 0.2f);
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(origin, size);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }

    bool CheckGrounded()
    {
        Vector2 origin = new Vector2(
            transform.position.x,
            transform.position.y - boxCollider.bounds.extents.y - 0.05f
        );

        Vector2 size = new Vector2(boxCollider.bounds.size.x * 0.8f, 0.2f);

        Collider2D hit = Physics2D.OverlapBox(origin, size, 0f, groundLayer);
        return hit != null;
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || isDead) return;

        currentHealth -= damage;
        animator.SetTrigger("Hit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }
}
