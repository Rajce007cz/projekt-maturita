using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class LeshenBoss : MonoBehaviour, IDamageable
{
    public enum BossState { Sleeping, Following, Charge, MeleeAttack, SummonRoots, Dead }
    public BossState currentState = BossState.Sleeping;

    [Header("Reference")]
    public Transform player; 
    public Collider2D meleeHitbox; 
    
    [Header("Životy")]
    public float maxHealth = 200f;
    private float currentHealth;
    public string bossName = "Ancient Leshen";

    [Header("Pohyb a Melee Útok")]
    public float moveSpeed = 2.5f;
    public float meleeAttackRange = 2f; 
    public float chargeDuration = 0.8f;
    public float meleeAttackDuration = 0.5f;
    public float meleeCooldown = 2f;
    private float stateTimer;
    private float meleeTimer;

    [Header("Kořenový Útok (AoE)")]
    public GameObject rootPrefab; 
    public float rootCooldownMin = 4f; 
    public float rootCooldownMax = 7f;
    [Tooltip("Maximální rádius, ve kterém se mohou kořeny objevit.")]
    public float rootSpawnRadius = 6f; 
    [Tooltip("Kolik kořenů se vyvolá najednou.")]
    public int rootsPerSummon = 5; 
    private float rootTimer;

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
        
        if (meleeHitbox != null) meleeHitbox.enabled = false;
        
        SwitchState(BossState.Sleeping);
    }

    void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.Sleeping) return;

        meleeTimer -= Time.deltaTime;
        rootTimer -= Time.deltaTime;

        switch (currentState)
        {
            case BossState.Following: HandleFollowing(); break;
            case BossState.Charge: HandleCharge(); break;
            case BossState.MeleeAttack: HandleMeleeAttack(); break;
            case BossState.SummonRoots: HandleSummonRoots(); break;
        }

        UpdateAnimations();
    }

    void HandleFollowing()
    {
        if (player == null) return;

        if (rootTimer <= 0)
        {
            SwitchState(BossState.SummonRoots);
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > meleeAttackRange)
        {
            Vector2 directionToPlayer = (player.position - transform.position).normalized;
            rb.linearVelocity = directionToPlayer * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            
            if (meleeTimer <= 0)
            {
                SwitchState(BossState.Charge);
            }
        }
    }

    void HandleCharge()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            SwitchState(BossState.MeleeAttack);
        }
    }

    void HandleMeleeAttack()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            meleeTimer = meleeCooldown;
            SwitchState(BossState.Following);
        }
    }

    void HandleSummonRoots()
    {
        rb.linearVelocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            rootTimer = Random.Range(rootCooldownMin, rootCooldownMax);
            SwitchState(BossState.Following);
        }
    }

    void SwitchState(BossState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case BossState.Following:
                if (meleeHitbox != null) meleeHitbox.enabled = false;
                break;

            case BossState.Charge:
                anim.SetTrigger("Charge");
                stateTimer = chargeDuration;
                break;

            case BossState.MeleeAttack:
                anim.SetTrigger("Attack");
                if (meleeHitbox != null) meleeHitbox.enabled = true;
                stateTimer = meleeAttackDuration;
                break;

            case BossState.SummonRoots:
                anim.SetTrigger("Summon");
                stateTimer = 1.2f; 
                SpawnRootCluster(); 
                break;
        }
    }

    // LOGIKA S HORIZONTÁLNÍM ZRCADLENÍM KOŘENŮ
    void SpawnRootCluster()
    {
        if (rootPrefab == null) return;

        for (int i = 0; i < rootsPerSummon; i++)
        {
            Vector3 finalSpawnPosition;
            Vector2 randomOffset;

            // 1. Vypočítáme pozici (stejná logika pro rozmanitost spawnů)
            if (Random.value < 0.3f && player != null)
            {
                // Zrcadlový spawn přes Leshena / spawn v dálce
                Vector2 directionToPlayer = (player.position - transform.position);
                Vector3 mirrorBasePosition = transform.position - (Vector3)directionToPlayer;
                randomOffset = Random.insideUnitCircle * (rootSpawnRadius * 0.5f);
                finalSpawnPosition = mirrorBasePosition + new Vector3(randomOffset.x, randomOffset.y, 0);
            }
            else if (player != null)
            {
                // Spawn u hráče
                randomOffset = Random.insideUnitCircle * 2.5f;
                finalSpawnPosition = player.position + new Vector3(randomOffset.x, randomOffset.y, 0);
            }
            else
            {
                randomOffset = Random.insideUnitCircle * rootSpawnRadius;
                finalSpawnPosition = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0);
            }

            // 2. Vytvoření kořenu BEZ ROTACE (vždy směřuje nahoru)
            GameObject newRoot = Instantiate(rootPrefab, finalSpawnPosition, Quaternion.identity);

            // --- NOVÁ ČÁST: NÁHODNÝ HORIZONTÁLNÍ FLIP ---
            
            Vector3 currentScale = newRoot.transform.localScale;
            
            // 50% šance, že kořen horizontálně převrátíme
            if (Random.value < 0.5f)
            {
                currentScale.x = -currentScale.x; // Změníme znaménko u X scale
            }
            
            newRoot.transform.localScale = currentScale;
        }

        Debug.Log($"Leshen vyvolal cluster {rootsPerSummon} kořenů, některé zrcadlově převrácené.");
    }

    void UpdateAnimations()
    {
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);
        Vector3 currentScale = transform.localScale;

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            if (rb.linearVelocity.x > 0) currentScale.x = Mathf.Abs(currentScale.x);
            else currentScale.x = -Mathf.Abs(currentScale.x);
        }
        else if (player != null)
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
        currentHealth -= damageAmount;
        BossUIManager.instance.UpdateHealth(currentHealth);

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        currentState = BossState.Dead;
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        if (meleeHitbox != null) meleeHitbox.enabled = false;
        
        BossUIManager.instance.DisableBossUI();

        BossQuestTarget questTarget = GetComponent<BossQuestTarget>();
        if (questTarget != null)
        {
            Debug.Log("Leshen umírá, posílám zprávu bariéře!");
            questTarget.ReportDeathToQuestManager();
        }
        else
        {
            Debug.LogWarning("Leshen na sobě nemá skript BossQuestTarget, takže bariéra se neotevře.");
        }
        Destroy(gameObject, 2f);
    }
    public void StartBossFight()
    {
        BossUIManager.instance.EnableBossUI(bossName, maxHealth);
        
        meleeTimer = meleeCooldown;
        rootTimer = Random.Range(rootCooldownMin, rootCooldownMax);
        
        SwitchState(BossState.Following);
    }
}