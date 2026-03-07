using UnityEngine;
using UnityEngine.UI;

public class EquipmentHUD : MonoBehaviour
{
    public static EquipmentHUD instance;

    [Header("Obrázky na hlavní obrazovce")]
    public Image weaponHUDIcon;
    public Image potionHUDIcon;

    [Header("Reference na reálné mřížky v inventáři")]
    [Tooltip("Sem přetáhni InventoryGrid, kam se dává zbraň")]
    public InventoryGrid weaponEquipGrid; 
    [Tooltip("Sem přetáhni InventoryGrid, kam se dává lektvar")]
    public InventoryGrid potionEquipGrid;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Aktualizujeme HUD hned po spuštění hry
        UpdateHUD();
    }

    // Tuto metodu zavoláme, když hráč přesune nějaký předmět
    public void UpdateHUD()
    {
        // 1. Zrcadlení Zbraně
        Item weapon = GetItemFromGrid(weaponEquipGrid);
        UpdateSlotVisual(weaponHUDIcon, weapon);

        // --- NOVÉ: Pošleme staty vybavené zbraně hráči ---
        PlayerCombat combat = FindObjectOfType<PlayerCombat>();
        if (combat != null)
        {
            // Pokud weapon není null, pošleme weapon.data, jinak pošleme null
            combat.UpdateWeaponStats(weapon != null ? weapon.data : null);
        }
        // ---------------------------------------------------

        // 2. Zrcadlení Lektvaru
        Item potion = GetItemFromGrid(potionEquipGrid);
        UpdateSlotVisual(potionHUDIcon, potion);
    }

    // Prohledá zadaný Equip Grid a vrátí item, který v něm leží
    private Item GetItemFromGrid(InventoryGrid grid)
    {
        if (grid == null) return null;

        for (int x = 0; x < grid.gridSize.x; x++)
        {
            for (int y = 0; y < grid.gridSize.y; y++)
            {
                if (grid.items[x, y] != null)
                {
                    return grid.items[x, y];
                }
            }
        }
        return null; // Grid je prázdný
    }

    // Nastaví obrázek na HUDu
    private void UpdateSlotVisual(Image hudIcon, Item item)
    {
        if (hudIcon == null) return;

        if (item != null && item.data != null)
        {
            // Máme item -> ukážeme ikonu
            hudIcon.sprite = item.data.icon;
            hudIcon.color = Color.white; // Plně viditelné
        }
        else
        {
            // Nemáme item -> schováme ikonu
            hudIcon.sprite = null;
            hudIcon.color = new Color(1f, 1f, 1f, 0f); // Průhledné
        }
    }
}