using UnityEngine;
using UnityEngine.EventSystems;

// PŘEDPOKLAD: ItemType je definován v ItemData.cs a je dostupný.
// Pro správnou kompilaci se ItemType PŘEDPOKLÁDÁ jako enum v ItemData.cs nebo v globálním namespace.
// Příklad definice ItemType (pokud by nebyl jinde):
/*
public enum ItemType
{
    Generic,
    Weapon,
    Armor,
    Potion
}
*/

[RequireComponent(typeof(RectTransform))]
public class InventoryGrid : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler // PŘIDÁNO: IPointerExitHandler
{
    [Header("Grid Config")]
    public Vector2Int gridSize;

    // Speciální nastavení pro Equip sloty
    [Header("Equip Settings")]

    [Header("Shop Settings")]
    public bool isShop = false;

    [Tooltip("Je tento grid speciální equip slot?")]
    public bool isEquipSlot = false;

    [Tooltip("Typ předmětů povolených v tomto slotu")]
    public ItemType allowedItemType = ItemType.Generic;


    public RectTransform rectTransform;
    public Item[,] items { get; set; }
    public Inventory inventory { get; private set; }

    
    // ZACHOVAT POUZE TUTO JEDNU DEFINICI Awake()
    private void Awake()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform != null)
        {
            // Nalezení Inventory manažeru (mělo by být voláno před AddItem)
            inventory = GameObject.FindObjectOfType<Inventory>();
            
            // TOTO JE KRITICKÉ: Inicializace pole items
            InitializeGrid();
        }
        else
        {
            Debug.LogError("(InventoryGrid) RectTransform not found!");
        }
    }


    /// <summary>
    /// Initialize matrices and grid size. Vynucuje velikost pro Equip sloty.
    /// </summary>
    // Musí být public, aby ji mohl volat ShopManager
    public void InitializeGrid()
    {
        // --- TOTO JE TA DŮLEŽITÁ ZMĚNA ---
        // Pokud už pole items existuje (např. proběhl Awake nebo už jsme to inicializovali),
        // tak vyskočíme ven. Tím zabráníme přepsání dat.
        if (items != null) return; 
        // ---------------------------------

        // Vynucení velikosti pro Equip sloty (používá se Vector2Int.x a .y)
        if (isEquipSlot)
        {
            if (allowedItemType == ItemType.Weapon)
            {
                gridSize = new Vector2Int(1, 2); 
            }
            else if (allowedItemType == ItemType.Potion)
            {
                gridSize = new Vector2Int(1, 1);
            }
            else
            {
                // Default pro equip slot (např. helma, prsten, rukavice)
                gridSize = new Vector2Int(1, 1);
            }
        }

        // Set items matrices
        items = new Item[gridSize.x, gridSize.y];

        // Set grid size
        Vector2 size = new Vector2(
            gridSize.x * InventorySettings.slotSize.x,
            gridSize.y * InventorySettings.slotSize.y
        );
        
        rectTransform.sizeDelta = size;
    }
    /// <summary>
    /// Add grid as main mouse grid.
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Kontrola, zda je inventář nalezen
        if (inventory != null)
        {
            inventory.gridOnMouse = this;
        }
    }
    
    /// <summary>
    /// Remove grid as main mouse grid if leaving.
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        // Tuto metodu potřebujeme, aby se vědělo, že myš opustila grid.
        if (inventory != null && inventory.gridOnMouse == this)
        {
            inventory.gridOnMouse = null;
        }
    }
    public Vector3 IndexToInventoryPosition(Item item, Vector2Int index)
{
    float slotWidth = InventorySettings.slotSize.x;
    float slotHeight = InventorySettings.slotSize.y;

    // střed slotu
    float x = index.x * slotWidth + slotWidth / 2f;
    float y = -index.y * slotHeight - slotHeight; // minus, protože UI y jde dolů

    return new Vector3(x, y, 0f);
}




}