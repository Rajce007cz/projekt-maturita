using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class Item : MonoBehaviour, IPointerClickHandler 
{
    public ItemData data;
    public Image icon;
    public Image background;

    public Vector2Int indexPosition { get; set; }
    public Inventory inventory { get; set; }
    public RectTransform rectTransform { get; set; }
    public InventoryGrid inventoryGrid { get; set; }

    private void Start()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        
        if (data != null)
        {
            if (icon != null) icon.sprite = data.icon;
            if (background != null) background.color = data.backgroundColor;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Detekován klik myší na item!");

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            ShopManager shop = FindObjectOfType<ShopManager>();
            
            if (shop != null && inventoryGrid == shop.shopGrid)
            {
                shop.BuyItem(this);
            }
        }
    }
}