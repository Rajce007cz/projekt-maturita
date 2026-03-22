using UnityEngine;

public class BossDamageHitbox : MonoBehaviour
{
    [Header("Nastavení poškození")]
    public float chargeDamage = 20f;

    // Protože je tento skript přímo na podobjektu, zavolá se POUZE tehdy, 
    // když hráč narazí do tohoto konkrétního útočného hitboxu.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(chargeDamage);
                Debug.Log($"PŘESNÝ ZÁSAH: Hitbox zranil hráče za {chargeDamage} HP!");
            }
        }
    }
}