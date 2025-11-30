using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Item : MonoBehaviour
{
    [Header("Data")]
    public ItemData data;

    [Header("UI")]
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
}