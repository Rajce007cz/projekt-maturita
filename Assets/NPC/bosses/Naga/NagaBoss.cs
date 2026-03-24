using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class NagaBoss : MonoBehaviour, IDamageable // <-- Nezapomeň na naši nálepku!
{
    public enum BossState { Sleeping, Repositioning, Charge, Attack, Dead }
    public BossState currentState = BossState.Sleeping;

    [Header("Reference")]
    public Transform player;
    public GameObject projectilePrefab; // Tady přetáhneš Prefab střely
    public Transform firePoint;         // Místo, odkud střela vyletí (např. ruka/hůl)

    [Header("Životy")]
    public float maxHealth = 120f;
    private float currentHealth;
    public string bossName = "Naga Sorceress";

    [Header("Pohyb a Udržování vzdálenosti")]
    public float moveSpeed = 3.5f;
    public float retreatSpeed = 2.5f;   // Rychlost couvání, když je hráč moc blízko
    public float preferredDistance = 6f;// Ideální vzdálenost od hráče
    public float distanceTolerance = 1.5f; // Tolerance (aby se neklepala na místě)

    [Header("Útok")]
    public float attackCooldown = 3f;
    public float chargeDuration = 0.8f; // Doba přípravy ("Telegraph")
    private float stateTimer;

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
        
        SwitchState(BossState.Sleeping);
    }

    void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.Sleeping) return;

        switch (currentState)
        {
            case BossState.Repositioning: HandleRepositioning(); break;
            case BossState.Charge: HandleCharge(); break;
            // Attack se vyřeší přes timer a rovnou se vrátí do Repositioning
        }
 // Naga by měla VŽDY koukat na hráče, i když couvá
        UpdateAnimations();
    }

    void HandleRepositioning()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Vector2 directionToPlayer = (player.position - transform.position).normalized;

        // 1. Zjišťování pozice
        if (distanceToPlayer > preferredDistance + distanceTolerance)
        {
            // Hráč je moc daleko -> jdeme k němu
            rb.linearVelocity = directionToPlayer * moveSpeed;
        }
        else if (distanceToPlayer < preferredDistance - distanceTolerance)
        {
            // Hráč je MOC BLÍZKO -> couváme pryč!
            rb.linearVelocity = -directionToPlayer * retreatSpeed;
        }
        else
        {
            // Jsme v ideální vzdálenosti -> zastavíme se a připravíme útok
            rb.linearVelocity = Vector2.zero;
            
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0)
            {
                SwitchState(BossState.Charge);
            }
        }
    }

    void HandleCharge()
    {
        rb.linearVelocity = Vector2.zero; // Při přípravě kouzla stojí na místě
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            SwitchState(BossState.Attack);
        }
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case BossState.Repositioning:
                break;

            case BossState.Charge:
                anim.SetTrigger("Charge"); // Příprava k útoku
                stateTimer = chargeDuration;
                break;

            case BossState.Attack:
                anim.SetTrigger("Attack"); // Samotný výstřel
                ShootProjectile();
                
                // Hned po výstřelu se vrátí k hlídání vzdálenosti
                stateTimer = attackCooldown;
                SwitchState(BossState.Repositioning);
                break;
        }
    }

    void ShootProjectile()
    {
        if (projectilePrefab != null && firePoint != null && player != null)
        {
            // Vypočítáme směr k hráči v momentě výstřelu
            Vector2 direction = (player.position - firePoint.position).normalized;
            
            // Určíme rotaci střely, aby letěla špičkou dopředu
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            Instantiate(projectilePrefab, firePoint.position, rotation);
        }
    }

    // NOVÉ: Naga kouká na hráče podle jeho pozice, ne podle toho kam jde
    void UpdateAnimations()
    {
        // 1. Nastavení rychlosti pro Animátor
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);

        Vector3 currentScale = transform.localScale;

        // 2. Kontrola pohybu do stran (s mrtvou zónou pro pohyb)
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            if (rb.linearVelocity.x > 0) 
            {
                currentScale.x = Mathf.Abs(currentScale.x);  // Jde doprava
            }
            else 
            {
                currentScale.x = -Mathf.Abs(currentScale.x); // Jde doleva
            }
        }
        // 3. Kontrola pozice hráče, když stojí
        else if (player != null)
        {
            // Spočítáme si přesný rozdíl na ose X
            float xDifference = player.position.x - transform.position.x;

            // ZMĚNA: Přidána mrtvá zóna! Reaguje jen, když je hráč zřetelně vlevo nebo vpravo.
            if (Mathf.Abs(xDifference) > 0.2f) 
            {
                if (xDifference > 0) 
                {
                    currentScale.x = Mathf.Abs(currentScale.x);  // Hráč je vpravo
                }
                else 
                {
                    currentScale.x = -Mathf.Abs(currentScale.x); // Hráč je vlevo
                }
            }
            // Pokud je xDifference např. 0.05 (jsi přesně pod ní), kód sem vůbec nevejde 
            // a 'currentScale' si zachová svou předchozí hodnotu.
        }

        transform.localScale = currentScale;
    }


    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        BossUIManager.instance.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        currentState = BossState.Dead;
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        
        BossUIManager.instance.DisableBossUI();
        Destroy(gameObject, 2f);
    }

    public void StartBossFight()
    {
        BossUIManager.instance.EnableBossUI(bossName, maxHealth);
        BossUIManager.instance.SetHpBarColor(Color.red); 
        stateTimer = attackCooldown; 
        SwitchState(BossState.Repositioning);
    }
}