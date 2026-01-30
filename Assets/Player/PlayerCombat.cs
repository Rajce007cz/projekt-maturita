using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    private const float AttackDuration = 0.5f;
    [Header("References")]
    public Animator playerAnimator;
    private RuntimeAnimatorController defaultAnimController; 
    private PlayerMovement playerMovement; // NOVÉ: Odkaz na pohybový skript pro staminu

    [Header("Input")]
    [Tooltip("Zde nastav tlačítko pro útok (např. Levé tlačítko myši).")]
    public InputAction attackAction;

    [Header("Základní staty (Bez zbraně)")]
    public float baseDamage = 5f;
    public float baseAttackRate = 1f;
    public float baseRange = 0.5f;

    [Header("Aktuální Combat Settings (Mění se automaticky)")]
    public float attackRate = 1f; 
    public float attackStaminaCost = 15f; // NOVÉ: Kolik staminy stojí jeden útok
    private float nextAttackTime = 0f;
    public bool isAttacking { get; private set; }

    [Header("Nastavení Zásahu (Hitbox)")]
    public Transform attackPoint;      
    public float attackRange = 0.5f;   
    public LayerMask enemyLayers;      
    public float attackDamage = 5f;   

    public float damageMultiplier = 1f; 
    [SerializeField] private float attackDuration = 0.5f;
    private void Awake()
    {
        attackAction.performed += ctx => TryAttack();
    }

    private void Start()
    {
        // Propojíme si PlayerMovement, abychom z něj mohli sát staminu
        playerMovement = GetComponent<PlayerMovement>();

        if (playerAnimator != null)
        {
            defaultAnimController = playerAnimator.runtimeAnimatorController;
        }

        UpdateWeaponStats(null);
    }

    private void OnEnable()
    {
        attackAction.Enable(); 
    }

    private void OnDisable()
    {
        attackAction.Disable(); 
    }

    public void UpdateWeaponStats(ItemData weaponData)
    {
        if (weaponData != null)
        {
            attackDamage = weaponData.damage;
            attackRate = weaponData.attackSpeed;
            attackRange = weaponData.range / 10f;
            
            // TIP: Tady bys do budoucna mohl napojit i různou spotřebu staminy podle zbraně!
            // attackStaminaCost = weaponData.staminaCost; 

            if (weaponData.weaponAnimController != null && playerAnimator != null)
            {
                playerAnimator.runtimeAnimatorController = weaponData.weaponAnimController;
            }
        }
        else
        {
            attackDamage = baseDamage;
            attackRate = baseAttackRate;
            attackRange = baseRange;

            if (playerAnimator != null && defaultAnimController != null)
            {
                playerAnimator.runtimeAnimatorController = defaultAnimController;
            }
        }

        Debug.Log($"[Combat] Aktuální staty: DMG = {attackDamage}, Rychlost = {attackRate}, Dosah = {attackRange}");
    }

    public void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            // ÚPRAVA: Zeptáme se PlayerMovementu, jestli můžeme ukousnout staminu
            if (playerMovement != null && playerMovement.TryConsumeStamina(attackStaminaCost))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
            else if (playerMovement == null)
            {
                // Pojistka, pokud by PlayerMovement z nějakého důvodu chyběl
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
            else
            {
                // Hráč nemá staminu - tady můžeš přidat např. zvukový efekt, že je hráč unavený
                Debug.Log("Není dostatek staminy na útok!");
            }
        }
    }

    private void Attack()
{
    
    if (attackPoint == null) return;

    // Animace a stav
    if (playerAnimator != null)
    {
        playerAnimator.SetTrigger("Attack");
        isAttacking = true;
        Invoke(nameof(ResetAttack), attackDuration);
    }

    // Detekce zasažených objektů
    Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
        attackPoint.position, attackRange, enemyLayers);

    // Aplikace poškození
    float damageDealt = attackDamage * damageMultiplier;
    foreach (Collider2D enemy in hitEnemies)
    {
        IDamageable target = enemy.GetComponentInParent<IDamageable>();
        target?.TakeDamage(damageDealt);
    }
}

    private void ResetAttack()
    {
        isAttacking = false; 
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}