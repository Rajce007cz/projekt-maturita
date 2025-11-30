using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.EventSystems;   

[RequireComponent(typeof(Inventory))]
public class InventoryController : MonoBehaviour
{
    public Inventory inventory { get; private set; }

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    public void Update()
    {
        if (inventory.selectedItem != null)
        {
            UpdateGridUnderMouse();
        }

        // Režim "Click-Click" (jedno kliknutí zvedne, druhé položí)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) 
        {
            // 1. MÁME VYBRANÝ ITEM -> CHCEME HO POLOŽIT NEBO PROHODIT
            if (inventory.selectedItem != null)
            {
                Vector2Int slot = inventory.GetSlotAtMouseCoords();
                bool isSlotValid = (slot.x != -1 && slot.y != -1);

                if (inventory.gridOnMouse != null && isSlotValid && !inventory.ReachedBoundary(slot, inventory.gridOnMouse))
                {
                    Item oldSelectedItem = inventory.selectedItem;
                    Item overlapItem = inventory.GetItemAtMouseCoords();

                    if (overlapItem != null)
                    {
                        inventory.SwapItem(overlapItem, oldSelectedItem);
                    }
                    else
                    {
                        inventory.MoveItem(oldSelectedItem);
                    }
                }
                else 
                {
                    // Kliknutí mimo validní grid item vrátí zpět
                    inventory.ForceRevertSelectedItem(); 
                }
            }
            // 2. NEMÁME VYBRANÝ ITEM -> CHCEME HO SEBRAT
            else 
            {
                UpdateGridUnderMouse();

                if (inventory.gridOnMouse != null)
                {
                    Vector2Int slot = inventory.GetSlotAtMouseCoords();
                    if (slot.x != -1 && !inventory.ReachedBoundary(slot, inventory.gridOnMouse))
                    {
                        SelectItemWithMouse();
                    }
                }
            }
        }

        // Aktualizace vizuální pozice drženého itemu
        if (inventory.selectedItem != null)
        {
            MoveSelectedItemToMouse();
        }
    }

    private void UpdateGridUnderMouse()
    {
        if (Mouse.current == null || EventSystem.current == null) return;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            InventoryGrid grid = result.gameObject.GetComponent<InventoryGrid>();
            if (grid != null)
            {
                inventory.gridOnMouse = grid;
                return;
            }
        }

        inventory.gridOnMouse = null;
    }

    private void SelectItemWithMouse()
    {
        Item item = inventory.GetItemAtMouseCoords();
        if (item != null)
        {
            inventory.SelectItem(item);
        }
    }

    private void MoveSelectedItemToMouse()
    {
        if (inventory.gridOnMouse == null) return;

        Vector2Int desiredSlot = inventory.GetSlotAtMouseCoords();
        
        if (desiredSlot.x == -1 || desiredSlot.y == -1) return;

        // Omezení, aby item vizuálně nevyjížděl spodní stranou mimo grid
        int maxValidY = inventory.gridOnMouse.gridSize.y - inventory.selectedItem.data.size.y;
        
        desiredSlot.y = Mathf.Min(desiredSlot.y, maxValidY);
        desiredSlot.y = Mathf.Max(0, desiredSlot.y);

        Vector3 localPosition = inventory.IndexToInventoryPosition(inventory.selectedItem, desiredSlot);
        Vector3 screenPosition = inventory.gridOnMouse.rectTransform.TransformPoint(localPosition);

        inventory.selectedItem.rectTransform.position = new Vector3(
            screenPosition.x,
            screenPosition.y,
            0f 
        );
    }
}