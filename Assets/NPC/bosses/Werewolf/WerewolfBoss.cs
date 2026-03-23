using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class WerewolfBoss : MonoBehaviour, IDamageable
{
    public enum BossState { Sleeping, Following, Telegraph, Charge, Rest, Dead }
    public BossState currentState = BossState.Sleeping;

    [Header("Reference")]
    public Transform player;
    public Collider2D damageHitbox; // Hitbox pro charge útok
    
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    public float minRestInterval = 10f; // Minimální čas mezi odpočinky v sekundách
    public float maxRestInterval = 20f; // Maximální čas
    private float restTimer;            // Samotný odpočet

    [Header("Životy a Fáze")]
    public float maxHealth = 150f;
    private float currentHealth;
    private bool isInvulnerable = false; // Kontrola nesmrtelnosti
    private bool hasRested = false;      // Aby odpočíval jen jednou (např. v půlce HP)

    [Header("Pohyb a Útok")]
    public float moveSpeed = 3f;
    public float chargeSpeed = 15f;
    public float telegraphDuration = 0.8f;
    public float chargeDuration = 0.5f; // Jak dlouho trvá charge útok
    public float attackCooldown = 2f;
    private float stateTimer;
    private Vector2 chargeDirection;

    [Header("Rest Fáze")]
    public GameObject wolfPrefab;       // Prefab malého vlka
    public Transform wolfSpawnPoint;    // Kde se vlk objeví
    public float restDuration = 4f;     // Jak dlouho boss odpočívá
    public Color normalHpColor = Color.red;
    public Color restHpColor = Color.gray;

    public string bossName = "Alpha Werewolf";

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
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        rb.gravityScale = 0f; 
        currentHealth = maxHealth;
        
        if(damageHitbox != null) damageHitbox.enabled = false; 
        
        SwitchState(BossState.Sleeping);
    }

    void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.Sleeping) return;

        switch (currentState)
        {
            case BossState.Following: HandleFollowing(); break;
            case BossState.Telegraph: HandleTelegraph(); break;
            case BossState.Charge: HandleCharge(); break;
            // V Rest stavu se o vše stará Coroutina, takže tady nic být nemusí
        }

        UpdateAnimations();
    }

    void HandleFollowing()
    {
        if (player == null) return;

        // NOVÉ: Odpočet do náhodného odpočinku
        restTimer -= Time.deltaTime;
        if (restTimer <= 0)
        {
            SwitchState(BossState.Rest);
            return; // Ukončíme funkci tady, aby nezačal útočit
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Jde za hráčem, dokud není dost blízko na charge
        if (distanceToPlayer > 3f) 
        {
            rb.linearVelocity = (player.position - transform.position).normalized * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            
            // Pokud je blízko a má nabitý útok, začne Telegraph
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0) 
            {
                SwitchState(BossState.Telegraph);
            }
        }
    }

    void HandleTelegraph()
    {
        rb.linearVelocity = Vector2.zero; // Zastaví se a připravuje útok
        stateTimer -= Time.deltaTime;
        
        if (stateTimer <= 0)
        {
            if (player != null) chargeDirection = (player.position - transform.position).normalized;
            SwitchState(BossState.Charge);
        }
    }

    void HandleCharge()
    {
        // ZMĚNA: Boss se při útoku úplně zastaví (nebude už "klouzat" vpřed)
        rb.linearVelocity = Vector2.zero; 
        
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            // Návrat k pronásledování
            SwitchState(BossState.Following);
            stateTimer = attackCooldown; // Nastaví cooldown pro další útok
        }
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;
        
        switch (newState)
        {
            case BossState.Following:
                if(damageHitbox != null) damageHitbox.enabled = false;
                break;

            case BossState.Telegraph:
                stateTimer = telegraphDuration;
                anim.SetTrigger("Telegraph"); // Přidej do Animátoru
                break;

            case BossState.Charge:
                stateTimer = chargeDuration;
                anim.SetTrigger("Charge"); // Tvoje melee attack animace
                if(damageHitbox != null) damageHitbox.enabled = true; // Zapne ubírání životů
                break;

            case BossState.Rest:
                StartCoroutine(RestRoutine());
                break;
        }
    }

    private IEnumerator RestRoutine()
    {
        // 1. Nastaví nesmrtelnost a zastaví bosse
        isInvulnerable = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Rest"); // Tvoje animace odpočinku
        
        // 2. Změní barvu HP na šedou
        BossUIManager.instance.SetHpBarColor(restHpColor);

        // 3. Spawne vlka
        if (wolfPrefab != null && wolfSpawnPoint != null)
        {
            Instantiate(wolfPrefab, wolfSpawnPoint.position, Quaternion.identity);
            Debug.Log("Vlkodlak přivolal vlka!");
        }

        // 4. Počká daný čas
        yield return new WaitForSeconds(restDuration);

        isInvulnerable = false;
        BossUIManager.instance.SetHpBarColor(normalHpColor);
        
        // NOVÉ: Vylosuje další náhodný čas pro příští odpočinek
        restTimer = Random.Range(minRestInterval, maxRestInterval);
        
        SwitchState(BossState.Following);
    }

    void UpdateAnimations()
    {
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);

        Vector3 currentScale = transform.localScale;
        
        // ZMĚNA ZDE: Prohozená logika. Pokud jde doprava (> 0), dáme plus. Pokud doleva (< 0), dáme mínus.
        if (rb.linearVelocity.x > 0.1f) 
        {
            currentScale.x = Mathf.Abs(currentScale.x); 
        }
        else if (rb.linearVelocity.x < -0.1f) 
        {
            currentScale.x = -Mathf.Abs(currentScale.x); 
        }
        
        transform.localScale = currentScale;
    }

    public void TakeDamage(float damageAmount)
    {
        // Pokud odpočívá, rány ignoruje!
        if (isInvulnerable)
        {
            Debug.Log("Boss je nezranitelný (Resting)!");
            return;
        }

        currentHealth -= damageAmount;
        BossUIManager.instance.UpdateHealth(currentHealth);

        // Kontrola, jestli nemá jít do Rest fáze (např. při 50% HP)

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
        if(damageHitbox != null) damageHitbox.enabled = false;
        
        BossUIManager.instance.DisableBossUI();
        
        // Volitelně: Najdi komponentu PlayerSouls a přidej duše, pokud to stále používáš
        // FindObjectOfType<PlayerSouls>()?.AddSouls(50);
        
        Destroy(gameObject, 2f);
    }

    public void StartBossFight()
    {
        BossUIManager.instance.EnableBossUI(bossName, maxHealth);
        BossUIManager.instance.SetHpBarColor(normalHpColor); // Pro jistotu nastaví červenou
        stateTimer = attackCooldown; // Chvíli počká, než poprvé zaútočí
        restTimer = Random.Range(minRestInterval, maxRestInterval);
        SwitchState(BossState.Following);
    }
}