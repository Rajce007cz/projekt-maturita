using UnityEngine;

public class IconProximitySwitcher : MonoBehaviour
{
    [Header("Nastavení ikon")]
    public SpriteRenderer iconRenderer; // Přetáhni sem SpriteRenderer té ikonky
    public Sprite farSprite;            // Ikona, když je hráč daleko
    public Sprite nearSprite;           // Ikona, když je hráč blízko

    [Header("Nastavení vzdálenosti")]
    public Transform playerTransform;   // Přetáhni sem hráče
    public float interactionDistance = 2f; // Na jakou vzdálenost se ikona změní

    void Update()
    {
        if (playerTransform == null || iconRenderer == null) return;

        // Výpočet vzdálenosti mezi objektem a hráčem
        float distance = Vector2.Distance(transform.position, playerTransform.position);

        // Přepínání ikon podle vzdálenosti
        if (distance <= interactionDistance)
        {
            iconRenderer.sprite = nearSprite;
        }
        else
        {
            iconRenderer.sprite = farSprite;
        }
    }

    // Pomůcka pro vizualizaci dosahu v Editoru
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}