using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class SamuraiBoss : MonoBehaviour, IDamageable
{
    // Přidány stavy pro celý průběh skoku a dvě fáze nečinnosti (Cutscene / Combat)
    public enum BossState { CutsceneIdle, CombatIdle, Moving, JumpCharge, JumpAirborne, Landing, Dead }
    public BossState currentState = BossState.CutsceneIdle;

    [Header("Reference")]
    public Transform player; 
    public Collider2D impactHitbox; // Hitbox pro dopad (může být kruh kolem bosse)
    
    [Header("Životy")]
    public float maxHealth = 400f;
    private float currentHealth;
    public string bossName = "Mega Samurai";

    [Header("Pohyb")]
    public float moveSpeed = 4f;
    public float combatIdleDuration = 1f; // Jak dlouho stojí po útoku, než se zas rozejde

    [Header("Skok / Charge Útok")]
    public float jumpCooldown = 5f;
    public float jumpChargeDuration = 0.8f; // Doba nápřahu na zemi
    public float jumpDuration = 1.2f;       // Jak dlouho letí vzduchem
    public float jumpArcHeight = 4f;        // Jak vysoko vyletí do vzduchu
    public float landingRecoveryTime = 1f;  // Jak dlouho klečí na zemi po dopadu
    public float landingDamageDuration = 0.3f; // Jak dlouho dává dopad poškození
    
    private float stateTimer;
    private float jumpCooldownTimer;
    private bool isHitboxActive = false;

    // Proměnné pro výpočet oblouku skoku
    private Vector2 jumpStartPos;
    private Vector2 jumpTargetPos;
    private bool hasSwitchedToDescend = false;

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
        
        if (impactHitbox != null) impactHitbox.enabled = false;
        
        // Spustíme animaci pro cutscénu (předpokládáme, že Animator má bool "InCutscene")
        anim.SetBool("InCutscene", true);
        SwitchState(BossState.CutsceneIdle);
    }

    void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.CutsceneIdle) return;

        jumpCooldownTimer -= Time.deltaTime;

        switch (currentState)
        {
            case BossState.CombatIdle: HandleCombatIdle(); break;
            case BossState.Moving: HandleMoving(); break;
            case BossState.JumpCharge: HandleJumpCharge(); break;
            case BossState.JumpAirborne: HandleJumpAirborne(); break;
            case BossState.Landing: HandleLanding(); break;
        }

        UpdateAnimations();
    }

    void HandleCombatIdle()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            SwitchState(BossState.Moving);
        }
    }

    void HandleMoving()
    {
        if (player == null) return;

        // Boss se snaží použít svůj mega skok, pokud má dobitý cooldown
        if (jumpCooldownTimer <= 0)
        {
            SwitchState(BossState.JumpCharge);
            return;
        }

        // Jinak normálně jde za hráčem
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        rb.linearVelocity = directionToPlayer * moveSpeed;
    }

    void HandleJumpCharge()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            SwitchState(BossState.JumpAirborne);
        }
    }

    void HandleJumpAirborne()
    {
        // Odpočet letu
        stateTimer -= Time.deltaTime;
        
        // Výpočet procenta cesty (0 = začátek, 1 = konec)
        float progress = 1f - (stateTimer / jumpDuration);
        
        if (progress >= 1f)
        {
            // Doletěli jsme do cíle
            rb.MovePosition(jumpTargetPos);
            SwitchState(BossState.Landing);
            return;
        }

        // --- MATEMATIKA OBLOUKU ---
        // 1. Lineární posun z bodu A do bodu B
        Vector2 currentPos = Vector2.Lerp(jumpStartPos, jumpTargetPos, progress);
        // 2. Přidání výšky pomocí Sinusové vlny (udělá to krásný kopeček)
        currentPos.y += Mathf.Sin(progress * Mathf.PI) * jumpArcHeight;
        
        rb.MovePosition(currentPos);

        // --- PŘEPÍNÁNÍ ANIMACE VE VZDUCHU (Nahoru -> Dolů) ---
        // Pokud jsme za půlkou cesty (progress > 0.5f) a ještě jsme nepřepnuli
        if (progress > 0.5f && !hasSwitchedToDescend)
        {
            anim.SetTrigger("Descend");
            hasSwitchedToDescend = true;
        }
    }

    void HandleLanding()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        // Vypnutí hitboxu chvíli po dopadu
        if (isHitboxActive && stateTimer <= landingRecoveryTime - landingDamageDuration)
        {
            if (impactHitbox != null) impactHitbox.enabled = false;
            isHitboxActive = false;
        }

        // Konec vzpamatovávání se po dopadu
        if (stateTimer <= 0)
        {
            jumpCooldownTimer = jumpCooldown; // Resetujeme cooldown na další skok
            SwitchState(BossState.CombatIdle);
        }
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;

        // Pojistka pro vypnutí hitboxu
        if (newState != BossState.Landing && impactHitbox != null)
        {
            impactHitbox.enabled = false;
        }

        switch (newState)
        {
            case BossState.CutsceneIdle:
                rb.linearVelocity = Vector2.zero;
                break;

            case BossState.CombatIdle:
                anim.SetTrigger("CombatIdle");
                stateTimer = combatIdleDuration;
                rb.linearVelocity = Vector2.zero;
                break;

            case BossState.Moving:
                // Tady už nic nesetujeme, Movement to řeší plynule
                break;

            case BossState.JumpCharge:
                anim.SetTrigger("Charge");
                stateTimer = jumpChargeDuration;
                break;

            case BossState.JumpAirborne:
                anim.SetTrigger("Ascend");
                hasSwitchedToDescend = false; // Reset hlídače pro let dolů
                stateTimer = jumpDuration;
                
                // Uložíme si pozice, abychom znali přesnou dráhu letu
                jumpStartPos = transform.position;
                // Skáče tam, kde je zrovna hráč
                jumpTargetPos = player != null ? player.position : transform.position; 
                break;

            case BossState.Landing:
                anim.SetTrigger("Land");
                stateTimer = landingRecoveryTime;
                
                // Zapneme poškození z dopadu!
                if (impactHitbox != null) impactHitbox.enabled = true;
                isHitboxActive = true;
                
                // Kamera by se tady mohla zatřást!
                Debug.Log("Samurai DOPADL na zem!");
                break;
        }
    }

    void UpdateAnimations()
    {
        // Pohyb zjišťujeme jen, pokud jsme ve stavu Moving
        bool isMoving = (currentState == BossState.Moving && rb.linearVelocity.magnitude > 0.1f);
        anim.SetBool("IsMoving", isMoving);

        // Boss se otáčí k hráči (kromě chvíle, kdy letí vzduchem nebo se vzpamatovává z dopadu)
        if (player != null && currentState != BossState.JumpAirborne && currentState != BossState.Landing)
        {
            Vector3 currentScale = transform.localScale;
            float xDifference = player.position.x - transform.position.x;
            
            if (Mathf.Abs(xDifference) > 0.1f)
            {
                if (xDifference > 0) currentScale.x = Mathf.Abs(currentScale.x);
                else currentScale.x = -Mathf.Abs(currentScale.x);
            }
            transform.localScale = currentScale;
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (currentState == BossState.Dead) return;

        // Pokud boss ještě pózoval v cutscéně a hráč ho praštil, rovnou ho probudíme
        if (currentState == BossState.CutsceneIdle)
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
        if (impactHitbox != null) impactHitbox.enabled = false;
        
        if (BossUIManager.instance != null) BossUIManager.instance.DisableBossUI();
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Detekce zásahu z dopadu (když je zapnutý impactHitbox)
        if (collision.CompareTag("Player") && impactHitbox != null && impactHitbox.enabled)
        {
            collision.SendMessage("TakeDamage", 30f, SendMessageOptions.DontRequireReceiver);
            Debug.Log("Mega Samurai tě rozdrtil při dopadu!");
        }
    }

    public void StartBossFight()
    {
        if (BossUIManager.instance != null)
        {
            BossUIManager.instance.EnableBossUI(bossName, maxHealth);
            BossUIManager.instance.SetHpBarColor(Color.magenta); // Unikátní barva pro Samuraie
        }
        
        // Zrušíme Cutscene mód v Animatoru
        anim.SetBool("InCutscene", false);
        
        jumpCooldownTimer = jumpCooldown; // Nemůže skočit hned první vteřinu
        
        SwitchState(BossState.CombatIdle);
    }
}