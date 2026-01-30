using UnityEngine;
using UnityEngine.InputSystem; 
using System; 
using UnityEngine.Events;

public static class InventorySettings
{
    public static readonly Vector2Int slotSize = new(32, 32);
    public static readonly float slotScale = 1f;
    // RotationSpeed odstraněn
}

public class Inventory : MonoBehaviour
{
    [Header("UI References")]
    public GameObject inventoryPanel;

    [Header("Input")]
    [SerializeField]
    private InputAction toggleInventoryAction;

    [Header("Settings")]
    public ItemData[] itemsData;
    public Item itemPrefab;

    

    [Header("Events")]
    public UnityEvent<ItemData> OnItemEquipped; 
    public UnityEvent OnItemUnequipped;

    public InventoryGrid gridOnMouse { get; set; }
    public InventoryGrid[] grids { get; private set; }
    public Item selectedItem { get; private set; }

    private Vector2Int originalIndexPosition;
    private InventoryGrid originalInventoryGrid;

    private void Awake()
    {
        grids = GameObject.FindObjectsOfType<InventoryGrid>();

        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        else Debug.LogError("Inventory Panel není přiřazen ve skriptu Inventory!");

        toggleInventoryAction.performed += ctx => ToggleInventory();
    }

    private void OnEnable() => toggleInventoryAction.Enable();
    private void OnDisable() => toggleInventoryAction.Disable();

    public void ToggleInventory()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }
    
    public bool CanPlaceItemInGrid(Item item, InventoryGrid targetGrid)
    {
        if (item.data == null) return false;

        if (targetGrid.isEquipSlot)
        {
            if (item.data.itemType != targetGrid.allowedItemType) return false;

            // ZMĚNA: Používáme přímo data.size (bez rotace)
            Vector2Int requiredSize = item.data.size; 
            
            if (requiredSize.x != targetGrid.gridSize.x || requiredSize.y != targetGrid.gridSize.y) return false;
        }
        
        return true;
    }

    public void SelectItem(Item item)
    {
        originalIndexPosition = item.indexPosition;
        originalInventoryGrid = item.inventoryGrid;

        ClearItemReferences(item);
        selectedItem = item;
        selectedItem.rectTransform.SetParent(transform);
        selectedItem.rectTransform.SetAsLastSibling();

        CanvasGroup group = selectedItem.GetComponent<CanvasGroup>();
        if (group != null) group.blocksRaycasts = false; 
    }

    private void DeselectItem()
    {
        if (selectedItem != null)
        {
            CanvasGroup group = selectedItem.GetComponent<CanvasGroup>();
            if (group != null) group.blocksRaycasts = true;
        }
        selectedItem = null;
    }
    
    public void ForceRevertSelectedItem()
    {
        if (selectedItem != null)
        {
            RevertItemToOriginalPosition(selectedItem);
            DeselectItem();
        }
    }

    public bool AddItem(ItemData itemData)
    {
        // ZMĚNA: Odstraněn cyklus "r" pro rotaci. Item se pokusí vložit jen jednou.
        for (int g = 0; g < grids.Length; g++)
        {
            if (grids[g].isEquipSlot || grids[g].isShop) continue; 
            
            for (int y = 0; y < grids[g].gridSize.y; y++)
            {
                for (int x = 0; x < grids[g].gridSize.x; x++)
                {
                    Vector2Int slotPosition = new Vector2Int(x, y);

                    // Kontrola místa pro standardní velikost
                    if (!ExistsItem(slotPosition, grids[g], itemData.size.x, itemData.size.y))
                    {
                        Item newItem = Instantiate(itemPrefab);
                        newItem.rectTransform = newItem.GetComponent<RectTransform>();
                        newItem.rectTransform.SetParent(grids[g].rectTransform);
                        
                        newItem.rectTransform.sizeDelta = new Vector2(
                            itemData.size.x * InventorySettings.slotSize.x * 2,
                            itemData.size.y * InventorySettings.slotSize.y * 2
                        );
                        
                        newItem.data = itemData;
                        newItem.indexPosition = slotPosition;
                        newItem.inventory = this;

                        // Zápis do gridu
                        for (int xx = 0; xx < itemData.size.x; xx++)
                        {
                            for (int yy = 0; yy < itemData.size.y; yy++)
                            {
                                int slotX = slotPosition.x + xx;
                                int slotY = slotPosition.y + yy;
                                grids[g].items[slotX, slotY] = newItem;
                            }
                        }

                        newItem.rectTransform.localPosition = IndexToInventoryPosition(newItem, newItem.indexPosition);
                        newItem.inventoryGrid = grids[g];
                        return true;
                    }
                }
            }
        }
        Debug.Log("(Inventory) Not enough slots found to add the item!");
        return false;
    }


    public void RemoveItem(Item item)
    {
        if (item != null)
        {
            ClearItemReferences(item);
            Destroy(item.gameObject);
            
            if (selectedItem == item) DeselectItem();
        }
    }


    public void MoveItem(Item item, bool deselectItemInEnd = true)
    {
        Vector2Int slotPosition = GetSlotAtMouseCoords();

        // Ochrana proti neplatné pozici (pokud GetSlotAtMouseCoords vrátí -1,-1)
        if (slotPosition.x == -1 || slotPosition.y == -1)
        {
             RevertItemToOriginalPosition(item);
             DeselectItem();
             return;
        }

        if (!CanPlaceItemInGrid(item, gridOnMouse))
        {
            RevertItemToOriginalPosition(item);
            DeselectItem(); 
            return;
        }

        // ZMĚNA: Použití item.data.size místo correctedSize
        if (ReachedBoundary(slotPosition, gridOnMouse, item.data.size.x, item.data.size.y))
        {
            RevertItemToOriginalPosition(item);
            return;
        }

        if (ExistsItem(slotPosition, gridOnMouse, item.data.size.x, item.data.size.y))
        {
            RevertItemToOriginalPosition(item);
            return;
        }
        
        item.indexPosition = slotPosition;
        item.rectTransform.SetParent(gridOnMouse.rectTransform);

        for (int x = 0; x < item.data.size.x; x++)
        {
            for (int y = 0; y < item.data.size.y; y++)
            {
                int slotX = item.indexPosition.x + x;
                int slotY = item.indexPosition.y + y;
                gridOnMouse.items[slotX, slotY] = item;
            }
        }

        item.rectTransform.localPosition = IndexToInventoryPosition(item, item.indexPosition);
        InventoryGrid oldGrid = originalInventoryGrid; 
        
        item.inventoryGrid = gridOnMouse;
        CheckEquipmentChange(oldGrid, gridOnMouse, item);

        if (deselectItemInEnd) DeselectItem();
    }
    
    public void SwapItem(Item overlapItem, Item oldSelectedItem)
    {
        if (!CanPlaceItemInGrid(oldSelectedItem, gridOnMouse))
        {
             RevertItemToOriginalPosition(oldSelectedItem);
             DeselectItem();
             return;
        }
        
        // ZMĚNA: Použití item.data.size
        if (ReachedBoundary(overlapItem.indexPosition, gridOnMouse, oldSelectedItem.data.size.x, oldSelectedItem.data.size.y))
        {
            return;
        }

        ClearItemReferences(overlapItem);

        if (ExistsItem(overlapItem.indexPosition, gridOnMouse, oldSelectedItem.data.size.x, oldSelectedItem.data.size.y))
        {
            RevertItemReferences(overlapItem);
            return;
        }

        if (gridOnMouse.isEquipSlot)
        {
            OnItemEquipped?.Invoke(oldSelectedItem.data);
        }
        
        SelectItem(overlapItem);
        MoveItem(oldSelectedItem, false);
    }
    
    public void RevertItemToOriginalPosition(Item item)
    {
        if (item == null || originalInventoryGrid == null)
        {
            Debug.LogError("Nelze vrátit item: Item nebo Původní Grid je null.");
            DeselectItem();
            return;
        }

        CanvasGroup group = item.GetComponent<CanvasGroup>();
        if (group != null) group.blocksRaycasts = true;
        
        item.indexPosition = originalIndexPosition;
        item.inventoryGrid = originalInventoryGrid;
        
        // ZMĚNA: Použití item.data.size
        for (int x = 0; x < item.data.size.x; x++)
        {
            for (int y = 0; y < item.data.size.y; y++)
            {
                int slotX = item.indexPosition.x + x;
                int slotY = item.indexPosition.y + y;
                item.inventoryGrid.items[slotX, slotY] = item;
            }
        }
        
        item.rectTransform.SetParent(originalInventoryGrid.rectTransform);
        item.rectTransform.localPosition = IndexToInventoryPosition(item, originalIndexPosition);
    }
    
    public void ClearItemReferences(Item item)
    {
        // ZMĚNA: Použití item.data.size
        for (int x = 0; x < item.data.size.x; x++)
        {
            for (int y = 0; y < item.data.size.y; y++)
            {
                int slotX = item.indexPosition.x + x;
                int slotY = item.indexPosition.y + y;

                if (item.inventoryGrid != null && item.inventoryGrid.items != null)
                {
                    item.inventoryGrid.items[slotX, slotY] = null;
                }
            }
        }
    }

    public void RevertItemReferences(Item item)
    {
        // ZMĚNA: Použití item.data.size
        for (int x = 0; x < item.data.size.x; x++)
        {
            for (int y = 0; y < item.data.size.y; y++)
            {
                int slotX = item.indexPosition.x + x;
                int slotY = item.indexPosition.y + y;
                item.inventoryGrid.items[slotX, slotY] = item;
            }
        }
    }

    public bool ExistsItem(Vector2Int slotPosition, InventoryGrid grid, int width = 1, int height = 1)
    {
        if (ReachedBoundary(slotPosition, grid, width, height)) return true;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int slotX = slotPosition.x + x;
                int slotY = slotPosition.y + y;

                if (grid.items[slotX, slotY] != null)
                {
                    if (grid.items[slotX, slotY] != selectedItem) return true;
                }
            }
        }
        return false;
    }

    public bool ReachedBoundary(Vector2Int slotPosition, InventoryGrid gridReference, int width = 1, int height = 1)
    {
        if (gridReference == null) return true;
        
        if (slotPosition.x + width > gridReference.gridSize.x || slotPosition.x < 0) return true;
        if (slotPosition.y + height > gridReference.gridSize.y || slotPosition.y < 0) return true;

        return false;
    }

    public Vector3 IndexToInventoryPosition(Item item, Vector2Int slotIndex)
    {
        // ZMĚNA: Použití item.data.size pro výpočet středu
        Vector3 inventorizedPosition = new()
        {
            x = slotIndex.x * InventorySettings.slotSize.x + InventorySettings.slotSize.x * item.data.size.x / 2,
            y = -(slotIndex.y * InventorySettings.slotSize.y + InventorySettings.slotSize.y * item.data.size.y / 2)
        };
        return inventorizedPosition;
    }

    // --- OPRAVA ZASEKÁVÁNÍ U EQUIP SLOTŮ ---
    public Vector2Int GetSlotAtMouseCoords()
{
    if (gridOnMouse == null) return new Vector2Int(-1, -1);

    // Ochrana před dělením nulou
    float scaleX = InventorySettings.slotSize.x * InventorySettings.slotScale;
    float scaleY = InventorySettings.slotSize.y * InventorySettings.slotScale;
    if (scaleX == 0f || scaleY == 0f) return new Vector2Int(-1, -1);

    // Získání pozice myši
    Vector2 mousePosition = Mouse.current != null 
        ? Mouse.current.position.ReadValue() 
        : Vector2.zero;

    // Převod do lokálních souřadnic gridu
    // Kamera je null pouze pro Screen Space Overlay — jinak předej správnou kameru
    RectTransformUtility.ScreenPointToLocalPointInRectangle(
        gridOnMouse.rectTransform,
        mousePosition,
        null,
        out Vector2 localPoint
    );

    // Kontrola hranic (Pivot: Top-Left = (0, 1) => X kladné, Y záporné)
    float width  = gridOnMouse.rectTransform.rect.width;
    float height = gridOnMouse.rectTransform.rect.height;

    if (localPoint.x < 0f || localPoint.x > width ||
        localPoint.y > 0f || localPoint.y < -height)
    {
        return new Vector2Int(-1, -1);
    }

    // Výpočet slotu
    Vector2Int slotPosition = new Vector2Int(
        Mathf.FloorToInt(localPoint.x  / scaleX),
        Mathf.FloorToInt(-localPoint.y / scaleY)
    );

    // Clamp pro drobné floating point odchylky na okraji gridu
    slotPosition.x = Mathf.Clamp(slotPosition.x, 0, gridOnMouse.gridSize.x - 1);
    slotPosition.y = Mathf.Clamp(slotPosition.y, 0, gridOnMouse.gridSize.y - 1);

    return slotPosition;
}

    public Item GetItemAtMouseCoords()
    {
        Vector2Int slotPosition = GetSlotAtMouseCoords();
        
        // Pokud jsme mimo grid (-1, -1), vrátíme null
        if (slotPosition.x == -1 || gridOnMouse == null) return null;

        if (!ReachedBoundary(slotPosition, gridOnMouse, 1, 1))
        {
            return GetItemFromSlotPosition(slotPosition);
        }
        return null;
    }

    public Item GetItemFromSlotPosition(Vector2Int slotPosition)
    {
        return gridOnMouse.items[slotPosition.x, slotPosition.y];
    }

    private void CheckEquipmentChange(InventoryGrid oldGrid, InventoryGrid newGrid, Item item)
    {
        if (newGrid.isEquipSlot)
        {
            OnItemEquipped?.Invoke(item.data);
            Debug.Log($"Equipped: {item.data.name}");
        }
        else if (oldGrid.isEquipSlot && !newGrid.isEquipSlot)
        {
            OnItemUnequipped?.Invoke();
            Debug.Log("Unequipped");
        }
    }
}