using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("References")]
    public GameObject shopPanel;
    public InventoryGrid shopGrid; // Ujisti se, že zde je přiřazen ten JEDINÝ ShopGrid
    public Inventory inventory;
    private List<ItemData> currentMerchantItems;

    private void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    public void OpenShop(List<ItemData> items)
{
    currentMerchantItems = items;
    if (shopPanel == null || shopGrid == null) return;

    // Pokud už je otevřeno, znovu neinicializujeme (řeší problém s vícenásobným E)
    if (shopPanel.activeSelf) return;

    shopPanel.SetActive(true);
    if (inventory != null && inventory.inventoryPanel != null)
        {
             inventory.inventoryPanel.SetActive(true); // Zapne inventář natvrdo
             
             // NEBO můžeš použít metodu ToggleInventory, ale SetActive(true) je jistější, 
             // aby se inventář nechtěně nezavřel, pokud už byl předtím náhodou otevřený.
        }
    // TRICK: Pokud má panel Scale 2, nastavíme Gridu 0.5. 
    // Výsledek (2 * 0.5) = 1. Tím pádem tvoje myš začne trefovat správné pixely.
    //shopGrid.rectTransform.localScale = new Vector3(0.5f, 0.5f, 1f);

    shopGrid.InitializeGrid();
    shopGrid.rectTransform.pivot = new Vector2(0, 1);

    PopulateShop(items);
}

    public void CloseShop()
    {
        if (shopPanel == null) return;
        
        ClearShop(); 
        shopPanel.SetActive(false);
        if (inventory != null && inventory.inventoryPanel != null)
        {
             inventory.inventoryPanel.SetActive(false); 
        }
    }

    private void PopulateShop(List<ItemData> items)
    {
        ClearShop(); 

        foreach (ItemData data in items)
        {
            // Zkusíme najít první volné místo v mřížce (zleva doprava, shora dolů)
            bool placed = false;
            
            for (int y = 0; y < shopGrid.gridSize.y; y++)
            {
                for (int x = 0; x < shopGrid.gridSize.x; x++)
                {
                    // Kontrola, zda se sem předmět vejde a zda je místo volné
                    if (CheckAvailableSpace(x, y, data.size.x, data.size.y))
                    {
                        CreateShopItem(data, x, y);
                        placed = true;
                        break; // Vyskočíme z vnitřního cyklu (x)
                    }
                }
                if (placed) break; // Vyskočíme z vnějšího cyklu (y), jdeme na další item
            }

            if (!placed)
            {
                Debug.LogWarning($"Předmět {data.name} se nevešel do obchodu!");
            }
        }
    }

    // Pomocná metoda pro kontrolu volného místa
    bool CheckAvailableSpace(int posX, int posY, int width, int height)
    {
        // 1. Kontrola hranic mřížky
        if (posX + width > shopGrid.gridSize.x || posY + height > shopGrid.gridSize.y)
        {
            return false;
        }

        // 2. Kontrola, zda jsou políčka prázdná
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (shopGrid.items[posX + x, posY + y] != null)
                {
                    return false; // Políčko je obsazené
                }
            }
        }

        return true;
    }

   private void CreateShopItem(ItemData data, int x, int y)
{
    if (inventory == null || inventory.itemPrefab == null) return;

    Item newItem = Instantiate(inventory.itemPrefab);
    RectTransform rect = newItem.GetComponent<RectTransform>();
    newItem.rectTransform = rect;

    rect.SetParent(shopGrid.rectTransform, false);
    
    // Reset transformací
    rect.localScale = Vector3.one;
    rect.localRotation = Quaternion.identity;
    
    // (Volitelné) Pokud v inventáři používáš pivot (0,1), odkomentuj toto. 
    // Pokud ti to ale rozbíjí pozici, nech to zakomentované a použijeme Offset níže.
    // rect.pivot = new Vector2(0, 1); 

    // Velikost
    rect.sizeDelta = new Vector2(
        data.size.x * InventorySettings.slotSize.x,
        data.size.y * InventorySettings.slotSize.y
    );

    newItem.data = data;
    newItem.indexPosition = new Vector2Int(x, y);
    newItem.inventory = inventory;
    newItem.inventoryGrid = shopGrid;

    // Zápis do logiky
    for (int xx = 0; xx < data.size.x; xx++)
    {
        for (int yy = 0; yy < data.size.y; yy++)
        {
            if (x + xx < shopGrid.gridSize.x && y + yy < shopGrid.gridSize.y)
                shopGrid.items[x + xx, y + yy] = newItem;
        }
    }

    // --- VÝPOČET ZÁKLADNÍ POZICE ---
    Vector3 pos = shopGrid.IndexToInventoryPosition(newItem, newItem.indexPosition);

    // =================================================================
    // --- RUČNÍ KOREKCE POZICE (OFFSET) JEN PRO SHOP ---
    // =================================================================
    
    // Pokud je to malý item (1x1), posuneme ho.
    if (data.size.x == 1 && data.size.y == 1)
    {
        // ZDE SI UPRAV ČÍSLA, DOKUD TO NESEDNE NA PIXEL PŘESNĚ
        // Pokud to potřebuješ nahoru, přičti k Y (např. +16 nebo +32)
        // Pokud to potřebuješ doleva, odečti od X (např. -16)
        
        float posunX = 0f;  
        float posunY = 16f; // Zkus 16, 32, nebo -16 podle toho, kam to ulítlo

        pos.x += posunX;
        pos.y += posunY;
    }
    
    // Pokud bys potřeboval posunout i zbraně, přidej else if (data.size.y == 2) ...

    // =================================================================

    rect.localPosition = pos;
}




    private void ClearShop()
    {
        if (shopGrid == null) return;

        // Procházíme pozpátku - to je nejbezpečnější způsob mazání v Unity
        for (int i = shopGrid.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = shopGrid.transform.GetChild(i);
            
            // Smažeme to POUZE pokud to má komponentu Item
            // (Tím nesmažeme pozadí, pokud ho máš jako Child objekt bez skriptu Item)
            if (child.GetComponent<Item>() != null)
            {
                Destroy(child.gameObject);
            }
        }
        
        // Vyčistit logická data
        if (shopGrid.items != null)
        {
            System.Array.Clear(shopGrid.items, 0, shopGrid.items.Length);
        }
    }
    // Přidej toto kamkoliv do třídy ShopManager
    public void BuyItem(Item itemToBuy)
{
    if (itemToBuy == null || inventory == null) return;

    PlayerSouls soulsManager = FindObjectOfType<PlayerSouls>();
    ItemData data = itemToBuy.data;

    if (soulsManager == null)
    {
        Debug.LogError("Ve scéně chybí objekt se skriptem PlayerSouls!");
        return;
    }

    if (!soulsManager.SpendSouls(data.price))
    {
        Debug.Log($"Nedostatek duší! Potřebuješ {data.price}.");
        return;
    }

    // Úspěšně zaplaceno, zkusíme vložit do inventáře
    if (!inventory.AddItem(data))
    {
        Debug.LogWarning("Není místo v inventáři, vracím duše!");
        soulsManager.AddSouls(data.price);
        return;
    }

    Debug.Log($"Zakoupeno: {data.itemName} za {data.price} duší.");

    // Vymazání itemu z paměti mřížky obchodu
    if (itemToBuy.inventoryGrid != null)
    {
        for (int xx = 0; xx < data.size.x; xx++)
        {
            for (int yy = 0; yy < data.size.y; yy++)
            {
                itemToBuy.inventoryGrid.items[
                    itemToBuy.indexPosition.x + xx,
                    itemToBuy.indexPosition.y + yy] = null;
            }
        }
    }

    // Zničení GameObject a odstranění z paměti merchanta
    Destroy(itemToBuy.gameObject);
    currentMerchantItems?.Remove(data);

    // Skrytí tooltipu
    TooltipManager.instance?.HideTooltip();
}

}