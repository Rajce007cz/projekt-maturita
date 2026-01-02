using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("References")]
    public GameObject shopPanel;
    public InventoryGrid shopGrid; 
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

        if (shopPanel.activeSelf) return;

        shopPanel.SetActive(true);
        if (inventory != null && inventory.inventoryPanel != null)
        {
             inventory.inventoryPanel.SetActive(true); 
        }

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
            bool placed = false;
            
            for (int y = 0; y < shopGrid.gridSize.y; y++)
            {
                for (int x = 0; x < shopGrid.gridSize.x; x++)
                {
                    if (CheckAvailableSpace(x, y, data.size.x, data.size.y))
                    {
                        CreateShopItem(data, x, y);
                        placed = true;
                        break; 
                    }
                }
                if (placed) break; 
            }

            if (!placed)
            {
                Debug.LogWarning($"Předmět {data.name} se nevešel do obchodu!");
            }
        }
    }

    bool CheckAvailableSpace(int posX, int posY, int width, int height)
    {
        if (posX + width > shopGrid.gridSize.x || posY + height > shopGrid.gridSize.y)
        {
            return false;
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (shopGrid.items[posX + x, posY + y] != null)
                {
                    return false; 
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
        
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
        
        rect.sizeDelta = new Vector2(
            data.size.x * InventorySettings.slotSize.x,
            data.size.y * InventorySettings.slotSize.y
        );

        newItem.data = data;
        newItem.indexPosition = new Vector2Int(x, y);
        newItem.inventory = inventory;
        newItem.inventoryGrid = shopGrid;

        for (int xx = 0; xx < data.size.x; xx++)
        {
            for (int yy = 0; yy < data.size.y; yy++)
            {
                if (x + xx < shopGrid.gridSize.x && y + yy < shopGrid.gridSize.y)
                    shopGrid.items[x + xx, y + yy] = newItem;
            }
        }

        rect.localPosition = shopGrid.IndexToInventoryPosition(newItem, newItem.indexPosition);
    }

    private void ClearShop()
    {
        if (shopGrid == null) return;

        for (int i = shopGrid.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = shopGrid.transform.GetChild(i);
            if (child.GetComponent<Item>() != null)
            {
                Destroy(child.gameObject);
            }
        }
        
        if (shopGrid.items != null)
        {
            System.Array.Clear(shopGrid.items, 0, shopGrid.items.Length);
        }
    }

    // Osekaná funkce pro sebrání předmětu zdarma
    public void BuyItem(Item itemToBuy)
    {
        if (itemToBuy == null || inventory == null) return;
        ItemData data = itemToBuy.data;

        // Zkusíme vložit do inventáře hráče
        if (!inventory.AddItem(data))
        {
            Debug.LogWarning("Není místo v inventáři!");
            return;
        }

        Debug.Log($"Vzato zdarma: {data.name}");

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

        // Zničení GameObject a odstranění ze seznamu obchodu
        Destroy(itemToBuy.gameObject);
        currentMerchantItems?.Remove(data);
    }
}