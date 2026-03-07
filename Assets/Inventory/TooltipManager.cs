using UnityEngine;
using TMPro; 
using UnityEngine.InputSystem;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager instance;

    [Header("Reference")]
    public GameObject tooltipPanel; 
    public TextMeshProUGUI tooltipText; 

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        HideTooltip();
    }

    private void Update()
    {
        if (tooltipPanel.activeSelf)
        {
            // Kontrola, jestli myš vůbec existuje (kvůli chybám)
            if (Mouse.current != null)
            {
                // Přečtení pozice myši přes Nový Input System
                Vector2 mousePos = Mouse.current.position.ReadValue();
                
                // Posun tooltipu kousek vedle kurzoru
                tooltipPanel.transform.position = new Vector3(mousePos.x + 15f, mousePos.y - 15f, 0f);
            }
        }
    }

    public void ShowTooltip(ItemData data, bool isInShop)
    {
        if (data == null) return;

        string info = $"<b>{data.itemName}</b>\n"; 

        if (isInShop)
        {
            info += $"<color=#4C7BE4>Cost: {data.price} Souls</color>\n\n";
        }
        else
        {
            info += "\n";
        }

        // Informace podle typu předmětu
        if (data.itemType == ItemType.Weapon)
        {
            info += $"Damage: {data.damage}\n";
            info += $"Attack Speed: {data.attackSpeed}\n";
            info += $"Range: {data.range}";
        }
        else if (data.itemType == ItemType.Potion)
        {
            info += $"Efect: {data.potionEffectDescription}";
        }

        tooltipText.text = info;
        tooltipPanel.SetActive(true);
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }
}