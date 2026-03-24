using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class NagaProjectile : MonoBehaviour
{
    [Header("Nastavení střely")]
    public float speed = 8f;
    public float damage = 15f;
    public float lifetime = 4f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ULTIMÁTNÍ OPRAVA: Místo Tagů se ptáme přímo na skripty!
        // Pokud střela narazí do Nagy (nebo jejího podobjektu), bude to ignorovat a letět dál.
        if (collision.GetComponentInParent<NagaBoss>() != null) 
        {
            return; 
        }

        // Pokud trefí hráče, sebereme mu životy
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"Naga trefila hráče za {damage} HP!");
            }
        }

        // Střela se po nárazu zničí (trefí hráče, zeď, podlahu...)
        Destroy(gameObject);
    }
}