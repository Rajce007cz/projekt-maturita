using UnityEngine;

public class LeshenRoot : MonoBehaviour
{
    [Header("Nastavení kořenu")]
    public float warningDuration = 1f; // Jak dlouho je vidět, než ublíží (varování)
    public float damage = 20f;
    public float damageRadius = 1.5f;  // Jak velkou plochu zasáhne
    public float lifeTime = 2.5f;      // Za jak dlouho se prefab úplně zničí

    public LayerMask playerLayer;      // Vrstva hráče (pro detekci zásahu)
    
    private bool hasStruck = false;

    void Start()
    {
        // Začne odpočet do samotného útoku
        Invoke(nameof(Strike), warningDuration);
        
        // Zničí objekt po uplynutí jeho životnosti
        Destroy(gameObject, lifeTime);
    }

    void Strike()
    {
        if (hasStruck) return;

        // Pokud máš animaci, jak kořen prudce vyrazí ze země, sem by přišel trigger:
        // GetComponent<Animator>().SetTrigger("Attack");

        // Najde všechny objekty ve vrstvě hráče v okruhu damageRadius
        Collider2D playerHit = Physics2D.OverlapCircle(transform.position, damageRadius, playerLayer);
        
        if (playerHit != null && playerHit.CompareTag("Player"))
        {
            PlayerHealth playerHealth = playerHit.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"Kořen zasáhl hráče za {damage} HP!");
            }
        }
        
        hasStruck = true;
    }

    // Tohle ti v Unity nakreslí červené kolečko, abys viděl, jak velký má kořen dosah
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}