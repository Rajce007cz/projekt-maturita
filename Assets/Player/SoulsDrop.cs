using UnityEngine;
using System.Collections; // Potřebujeme pro Coroutiny (časování)

[RequireComponent(typeof(BoxCollider2D))]
public class SoulsDrop : MonoBehaviour
{
    public int soulsInside = 0; 
    
    [Header("Nastavení sbírání")]
    public float pickupDelay = 1.5f; // Jak dlouho po spawnu nejdou duše sebrat
    private bool canBePickedUp = false;

    private void Start()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        
        // Spustí časovač, aby se duše nedaly sebrat okamžitě po vyhození
        StartCoroutine(EnablePickupDelay());
    }

    private IEnumerator EnablePickupDelay()
    {
        yield return new WaitForSeconds(pickupDelay);
        canBePickedUp = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. POJISTKA: Uplynul už čas na sebrání?
        if (!canBePickedUp) return;

        if (other.CompareTag("Player"))
        {
            // 2. POJISTKA: Je hráč mrtvý? (Mrtvoly duše nesbírají)
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null && playerHealth.isDead)
            {
                return; // Ignorujeme kolizi, hráč leží mrtvý
            }

            // Pokud hráč žije, přidáme duše
            PlayerSouls ps = other.GetComponent<PlayerSouls>();
            if (ps != null)
            {
                ps.AddSouls(soulsInside);
                Debug.Log($"Hráč úspěšně sebral {soulsInside} duší zpět!");

                // Zničíme objekt z mapy
                Destroy(gameObject);
            }
        }
    }
}