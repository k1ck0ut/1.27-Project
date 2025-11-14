using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float detectionRadius = 12f;
    public float chaseRadius = 24f;
    public float detectionDelay = 1.3f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;
    public float attackCooldown = 1.5f;
    public int maxHealth = 3;
    public float jumpForce = 2f;
    public Transform groundCheck;

    public LayerMask playerLayer;
    public LayerMask groundLayer;
    public Transform attackPoint;
    public float attackPointRadius = 2f;

    private Transform player;
    private float lastAttackTime = Mathf.NegativeInfinity;
    private int currentHealth;
    private Rigidbody2D rb;
    private Animator animator;

    private bool playerDetected = false;
    private float detectionTimer = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRadius)
        {
            detectionTimer += Time.deltaTime;
            if (detectionTimer >= detectionDelay)
                playerDetected = true;
        }
        else if (distance > chaseRadius)
        {
            playerDetected = false;
            detectionTimer = 0f;
        }

        if (playerDetected)
        {
            if (distance > attackRange && IsGrounded() && player.position.y - transform.position.y > 1f)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            if (distance > attackRange)
            {
                MoveTowardsPlayer();
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
                SetRun(0f);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            SetRun(0f);
        }

        Flip();
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
        SetRun(1f);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    void Attack()
    {
        if (animator != null)
            animator.SetTrigger("Use");

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, attackPointRadius, playerLayer);
        foreach (Collider2D p in hitPlayers)
        {
            PlayerController playerScript = p.GetComponent<PlayerController>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(1);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (animator != null)
            animator.SetTrigger("Hit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (animator != null)
            animator.SetTrigger("Death");

        if (Timer.instance != null)
            Timer.instance.AddTime(3f);

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddKillPoints();
        }

        Destroy(gameObject, 0.5f);
    }

    void Flip()
    {
        if (player != null)
        {
            Vector3 scale = transform.localScale;
            scale.x = player.position.x > transform.position.x ? 5 : -5;
            transform.localScale = scale;
        }
    }

    void SetRun(float running)
    {
        if (animator != null)
            animator.SetFloat("Run", running);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);

        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackPointRadius);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
        }
    }
}