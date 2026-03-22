using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class StoneBoss : MonoBehaviour, IDamageable
{
    public enum BossState { Sleeping, Pacing, Telegraph, Charge, Recovery }
    public BossState currentState = BossState.Sleeping; // Výchozí stav je spánek

    [Header("Reference")]
    public Transform player;
    public Transform arenaCenter;
    public Collider2D damageHitbox; // SEM přetáhni ten tvůj podobjekt s Triggerem!
    
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer; // Pro otáčení doleva/doprava

    [Header("Životy")]
    public float maxHealth = 100;
    private float currentHealth;


    [Header("Nastavení Arény a Pohybu")]
    public float arenaRadius = 8f;
    public float pacingSpeed = 2f;
    public float chargeSpeed = 15f;
    public float pacingDuration = 3f;
    public float telegraphDuration = 0.8f;
    public float recoveryDuration = 1.5f;
    
    public string bossName = "Stone Knight";

    private float stateTimer;
    private Vector2 chargeDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        rb.gravityScale = 0f; 
        currentHealth = maxHealth;
        
        // Na začátku je damage hitbox vypnutý (zraňuje jen při Charge)
        if(damageHitbox != null) damageHitbox.enabled = false; 
        
        SwitchState(BossState.Sleeping);
    }

    void Update()
    {
        
        switch (currentState)
        {
            case BossState.Sleeping: break; // Nic nedělá
            case BossState.Pacing: HandlePacing(); break;
            case BossState.Telegraph: HandleTelegraph(); break;
            case BossState.Charge: HandleCharge(); break;
            case BossState.Recovery: HandleRecovery(); break;
        }

        CheckArenaBounds();
        UpdateAnimations();
    }

    // --- LOGIKA STAVŮ (Zjednodušeno pro přehlednost, doplň si z předchozího kódu) ---
    void HandlePacing()
    {
        if (player != null)
        {
            // 1. Zjistíme, jak daleko je hráč
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            // 2. Boss půjde k hráči JEN v případě, že je dál než 1.5 jednotky
            if (distanceToPlayer > 1.8f) 
            {
                rb.linearVelocity = (player.position - transform.position).normalized * pacingSpeed;
            }
            else
            {
                // Pokud je už u hráče, zastaví se (nebude do něj najíždět)
                rb.linearVelocity = Vector2.zero;
            }
        }
        
        // Odpočet do dalšího útoku (Telegraph)
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0) 
        {
            SwitchState(BossState.Telegraph);
        }
    }

    void HandleTelegraph()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            if (player != null) chargeDirection = (player.position - transform.position).normalized;
            SwitchState(BossState.Charge);
        }
    }

    void HandleCharge() { rb.linearVelocity = chargeDirection * chargeSpeed; }

    void HandleRecovery()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0) SwitchState(BossState.Pacing);
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;
        
        switch (newState)
        {
            case BossState.Pacing:
                stateTimer = pacingDuration;
                break;

            case BossState.Telegraph:
                stateTimer = telegraphDuration;
                // Zde jsme smazali anim.SetTrigger("Telegraph");
                break;

            case BossState.Charge:
                anim.SetTrigger("Charge"); 
                if(damageHitbox != null) damageHitbox.enabled = true;
                break;

            case BossState.Recovery:
                stateTimer = recoveryDuration;
                if(damageHitbox != null) damageHitbox.enabled = false;
                // Zde jsme smazali anim.SetTrigger("Recovery");
                break;
        }
    }

    void CheckArenaBounds()
    {
        if (arenaCenter == null) return;
        float distance = Vector2.Distance(transform.position, arenaCenter.position);
        if (distance > arenaRadius)
        {
            Vector2 dirFromCenter = ((Vector2)transform.position - (Vector2)arenaCenter.position).normalized;
            transform.position = (Vector2)arenaCenter.position + dirFromCenter * arenaRadius;

            if (currentState == BossState.Charge) SwitchState(BossState.Recovery);
        }
    }

    // --- ANIMACE A OTÁČENÍ ---
    void UpdateAnimations()
    {
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);

        // 1. Přečteme si aktuální velikost bosse, kterou jsi mu nastavil v Unity
        Vector3 currentScale = transform.localScale;

        // 2. Podle směru pohybu mu pouze změníme znaménko na ose X
        // Mathf.Abs zajistí, že vezmeme jeho velikost v kladném čísle, a my si jen určíme, jestli tam dáme mínus
        if (rb.linearVelocity.x > 0.1f) 
        {
            // Boss jede doprava (dáme mínus, protože tvůj sprite je v základu nakreslený doleva)
            currentScale.x = -Mathf.Abs(currentScale.x); 
        }
        else if (rb.linearVelocity.x < -0.1f) 
        {
            // Boss jede doleva (necháme plus)
            currentScale.x = Mathf.Abs(currentScale.x); 
        }

        // 3. Aplikujeme zpět jeho velikost i s (případně) novým otočením
        transform.localScale = currentScale;
    }

    // --- SYSTÉM ŽIVOTŮ ---
    public void TakeDamage(float damageAmount)
{
    currentHealth -= damageAmount;

    // NOVÉ: Pošleme informaci do našeho UI na obrazovce
    BossUIManager.instance.UpdateHealth(currentHealth);

    if (currentHealth <= 0)
    {
        Die();
    }
}

    void Die()
    {
        FindObjectOfType<PlayerSouls>().AddSouls(10);
        // Co se stane, když umře
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        this.enabled = false; // Vypne tento skript, aby se boss přestal hýbat
        if(damageHitbox != null) damageHitbox.enabled = false;
        BossUIManager.instance.DisableBossUI();
        Destroy(gameObject, 1.5f);
        Debug.Log("Boss byl poražen!");
        // Zde pak můžeš načíst další level, dropnout loot, atd.
    }
    // Tuto funkci zavolá náš Trigger, když hráč vstoupí do arény
    public void StartBossFight()
    {
        SwitchState(BossState.Pacing);
        BossUIManager.instance.EnableBossUI(bossName, maxHealth);

        // Pokud máš animaci probuzení/zařvání, můžeš ji spustit tady:
        // anim.SetTrigger("WakeUp");
    }
}