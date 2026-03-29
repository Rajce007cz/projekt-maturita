using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class WarriorBoss : MonoBehaviour, IDamageable
{
    public enum BossState { Sleeping, Moving, Attacking, Dashing, Dead }
    public BossState currentState = BossState.Sleeping;

    [Header("Reference")]
    public Transform player; 
    public Collider2D attackHitbox; 
    
    [Header("Životy")]
    public float maxHealth = 300f;
    private float currentHealth;
    public string bossName = "Fallen Knight";

    [Header("Pohyb a Melee Útok")]
    public float moveSpeed = 3.5f;
    public float attackRange = 1.5f; 
    
    [Tooltip("Doba nápřahu předtím, než meč začne dávat poškození.")]
    public float attackWindUp = 0.3f; // NOVÉ: Čas nápřahu
    [Tooltip("Jak dlouho meč dává poškození.")]
    public float attackDuration = 0.3f; // Zkrátil jsem to, ať nenechává meč zapnutý moc dlouho
    public float attackCooldown = 1.5f;
    
    private float stateTimer;
    private float attackTimer;
    private bool isHitboxActive = false; // NOVÉ: Hlídač zapnutého meče

    [Header("Dash")]
    public float dashForce = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 4f;
    public float dashRange = 5f; 
    private float dashTimer;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        if (player == null)
        {
            // Najde v celé scéně objekt, který má Tag "Player"
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            
            if (playerObject != null)
            {
                // Uloží si jeho pozici (Transform) do naší proměnné
                player = playerObject.transform;
                Debug.Log(bossName + " úspěšně našel hráče ve scéně!");
            }
            else
            {
                Debug.LogError("POZOR: Boss nenašel hráče! Zkontroluj, zda má hráč Tag 'Player'.");
            }
        }
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0f;
        currentHealth = maxHealth;
        
        if (attackHitbox != null) attackHitbox.enabled = false;
        
        SwitchState(BossState.Sleeping);
    }

    void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.Sleeping) return;

        attackTimer -= Time.deltaTime;
        dashTimer -= Time.deltaTime;

        switch (currentState)
        {
            case BossState.Moving: HandleMoving(); break;
            case BossState.Attacking: HandleAttacking(); break;
            case BossState.Dashing: HandleDashing(); break;
        }

        UpdateAnimations();
    }

    void HandleMoving()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > dashRange && dashTimer <= 0)
        {
            SwitchState(BossState.Dashing);
            return;
        }

        if (distanceToPlayer > attackRange)
        {
            Vector2 directionToPlayer = (player.position - transform.position).normalized;
            rb.linearVelocity = directionToPlayer * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            
            if (attackTimer <= 0)
            {
                SwitchState(BossState.Attacking);
            }
        }
    }

    void HandleAttacking()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        // NOVÉ: Zapneme hitbox až v momentě, kdy skončí nápřah (attackWindUp)
        // Když stateTimer klesne na úroveň attackDuration, znamená to, že wind-up čas uběhl.
        if (stateTimer <= attackDuration && !isHitboxActive)
        {
            if (attackHitbox != null) attackHitbox.enabled = true;
            isHitboxActive = true;
        }

        if (stateTimer <= 0)
        {
            attackTimer = attackCooldown;
            SwitchState(BossState.Moving);
        }
    }

    void HandleDashing()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            rb.linearVelocity = Vector2.zero;
            dashTimer = dashCooldown;
            SwitchState(BossState.Moving);
        }
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case BossState.Moving:
                if (attackHitbox != null) attackHitbox.enabled = false;
                break;

            case BossState.Attacking:
                anim.SetTrigger("Attack");
                isHitboxActive = false; // Resetujeme hlídače
                if (attackHitbox != null) attackHitbox.enabled = false; // Zatím vypnuto (boss se jen napřahuje)
                
                // Čas útoku je teď součet nápřahu a samotného seknutí
                stateTimer = attackWindUp + attackDuration; 
                break;

            case BossState.Dashing:
                anim.SetTrigger("Dash");
                float facingDirection = Mathf.Sign(transform.localScale.x);
                rb.linearVelocity = new Vector2(facingDirection * dashForce, 0f);
                stateTimer = dashDuration; 
                break;
        }
    }

    void UpdateAnimations()
    {
        bool isMoving = (currentState == BossState.Moving && rb.linearVelocity.magnitude > 0.1f);
        anim.SetBool("IsMoving", isMoving);

        Vector3 currentScale = transform.localScale;

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            if (rb.linearVelocity.x > 0) currentScale.x = Mathf.Abs(currentScale.x);
            else currentScale.x = -Mathf.Abs(currentScale.x);
        }
        else if (player != null && currentState != BossState.Attacking && currentState != BossState.Dashing)
        {
            float xDifference = player.position.x - transform.position.x;
            if (Mathf.Abs(xDifference) > 0.1f)
            {
                if (xDifference > 0) currentScale.x = Mathf.Abs(currentScale.x);
                else currentScale.x = -Mathf.Abs(currentScale.x);
            }
        }
        transform.localScale = currentScale;
    }

    public void TakeDamage(float damageAmount)
    {
        if (currentState == BossState.Dead) return;

        if (currentState == BossState.Sleeping)
        {
            StartBossFight();
        }

        currentHealth -= damageAmount;
        if (BossUIManager.instance != null) BossUIManager.instance.UpdateHealth(currentHealth);

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        currentState = BossState.Dead;
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        if (attackHitbox != null) attackHitbox.enabled = false;
        
        if (BossUIManager.instance != null) BossUIManager.instance.DisableBossUI();
        Destroy(gameObject, 2f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && attackHitbox != null && attackHitbox.enabled)
        {
            collision.SendMessage("TakeDamage", 15f, SendMessageOptions.DontRequireReceiver);
        }
    }

    public void StartBossFight()
    {
        if (BossUIManager.instance != null)
        {
            BossUIManager.instance.EnableBossUI(bossName, maxHealth);
            BossUIManager.instance.SetHpBarColor(Color.red); 
        }
        
        attackTimer = attackCooldown;
        dashTimer = dashCooldown;
        
        SwitchState(BossState.Moving);
    }
}