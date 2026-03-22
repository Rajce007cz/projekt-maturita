using UnityEngine;
using UnityEngine.UI;

public class ChaseNPC : MonoBehaviour, IDamageable
{
    [Header("Zdraví NPC")]
    public float maxHealth = 50f;
    private float currentHealth;
    public Image npcHpBar;

    [Header("Nastavení pohybu")]
    public float speed = 3f;
    public float chaseDistance = 5f;
    public float stopDistance = 0.8f;

    [Header("Nastavení útoku")]
    public float attackDamage = 10f;
    public float attackCooldown = 2f;      // Celkový čas, než může zaútočit znovu
    public float attackChargeTime = 0.6f;  // Jak dlouho trvá nápřah (zpoždění poškození)
    
    private float nextAttackTime = 0f;
    private bool isAttacking = false;      // Hlídá, jestli zrovna probíhá útok

    [Header("Reference")]
    public Transform player;
    

    private Animator animator;
    private bool isFacingRight = true;
    private bool isDead = false;

    // ... (Funkce Start zůstává naprosto stejná jako předtím) ...
    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        UpdateHpBar();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
        }
    }

    void Update()
    {
        if (isDead || player == null) return;

        // NOVÉ: Pokud NPC zrovna útočí (charguje), zbytek kódu se přeskočí a NPC nebude chodit
        if (isAttacking) return; 

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseDistance && distanceToPlayer > stopDistance)
        {
            ChasePlayer();
        }
        else if (distanceToPlayer <= stopDistance)
        {
            StopChasing();

            // Pokud vypršel cooldown, můžeme začít útočit
            if (Time.time >= nextAttackTime)
            {
                StartAttack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            StopChasing();
        }
    }

    // ... (Funkce ChasePlayer a StopChasing zůstávají stejné) ...
    void ChasePlayer()
    {
        if (animator != null) animator.SetBool("isWalking", true);

        Vector2 targetPosition = player.position;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (player.position.x > transform.position.x && !isFacingRight) Flip();
        else if (player.position.x < transform.position.x && isFacingRight) Flip();
    }

    void StopChasing()
    {
        if (animator != null) animator.SetBool("isWalking", false);
    }

    // NOVÉ FUNKCE PRO ÚTOK:
    void StartAttack()
    {
        isAttacking = true; // Zastavíme pohyb NPC
        if (animator != null) animator.SetTrigger("Attack");

        // Začne se odpočítávat čas nápřahu. Jakmile vyprší, zavolá se funkce DealDamage
        Invoke(nameof(DealDamage), attackChargeTime);

        // Počkáme celou dobu (nápřah + nějaký čas na dokončení animace) a pak útok ukončíme
        Invoke(nameof(FinishAttack), attackChargeTime + 0.4f);
    }

    void DealDamage()
    {
        // NPC nesmí dát poškození, pokud ho hráč stihl mezitím zabít
        if (isDead || player == null) return;

        // Zkontrolujeme znovu vzdálenost! Pokud hráč stihl utéct pryč, útok promáchne.
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        // Přidáme malou toleranci (+ 0.2f), ať to není přehnaně těžké trefit
        if (distanceToPlayer <= stopDistance + 0.2f) 
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("NPC úspěšně seklo hráče!");
            }
        }
        else
        {
            Debug.Log("Hráč stihl úderu uhnout!");
        }
    }

    void FinishAttack()
    {
        isAttacking = false; // Útok skončil, NPC může zase chodit
    }

    // ... (Funkce TakeDamage, UpdateHpBar, Die, Flip a OnDrawGizmosSelected zůstávají stejné jako minule) ...
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        UpdateHpBar();
        if (currentHealth <= 0) Die();
    }

    void UpdateHpBar()
    {
        if (npcHpBar != null) npcHpBar.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        isDead = true;

        FindObjectOfType<PlayerSouls>().AddSouls(3); // Číslo 20 změň na to, kolik duší má tento nepřítel zanechat
        
        // 2. Spustíme animaci smrti
        if (animator != null) animator.SetTrigger("isDead"); 
        
        // 3. Schováme HP bar, ať nesvítí nad prázdným místem
        if (npcHpBar != null) npcHpBar.transform.parent.gameObject.SetActive(false);

        // 4. Vypneme kolize (aby přes mrtvolu mohl hráč projít, než zmizí)
        GetComponent<Collider2D>().enabled = false;
        
        // 5. Zastavíme fyziku, ať se mrtvola nikam neklouže
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 6. Vypneme tento skript (Update už se nebude volat)
        this.enabled = false; 

        // 7. ZNIČENÍ OBJEKTU:
        // Číslo 1.5f znamená, že objekt zmizí přesně za 1.5 vteřiny. 
        // Změň toto číslo podle toho, jak dlouhá je tvá animace smrti!
        Destroy(gameObject, 1.5f);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        
        // 1. Otočení samotného NPC
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f; 
        transform.localScale = localScale;

        // 2. OPRAVA: Otočení Canvasu s HP barem do protisměru
        if (npcHpBar != null)
        {
            // Najdeme Canvas (rodiče našeho HP baru)
            Transform canvasTransform = npcHpBar.transform.parent; 
            
            // Otočíme ho naopak
            Vector3 canvasScale = canvasTransform.localScale;
            canvasScale.x *= -1f; 
            canvasTransform.localScale = canvasScale;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}