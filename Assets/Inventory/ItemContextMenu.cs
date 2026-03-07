using UnityEngine;
using UnityEngine.UI;

public class ItemContextMenu : MonoBehaviour
{
    public static ItemContextMenu instance;

    [Header("UI Reference")]
    public GameObject menuPanel; // Okénko "Zahodit"
    public Button dropButton;    // Samotné tlačítko Zahodit
    public Button closeBackgroundButton; // Neviditelné pozadí

    private Item itemToDrop;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        // Nastavíme, co mají tlačítka dělat po kliknutí
        if (dropButton != null) dropButton.onClick.AddListener(DropItem);
        if (closeBackgroundButton != null) closeBackgroundButton.onClick.AddListener(HideMenu);

        HideMenu(); // Na začátku schováme
    }

    public void ShowMenu(Item item, Vector2 mousePos)
    {
        itemToDrop = item;
        
        // Posuneme okénko k myši (přidáme malý offset, aby nebylo přímo pod kurzorem)
        menuPanel.transform.position = new Vector3(mousePos.x + 10f, mousePos.y - 10f, 0f);
        
        // Zobrazíme neviditelné pozadí i samotné menu
        closeBackgroundButton.gameObject.SetActive(true);
        menuPanel.SetActive(true);
    }

    public void HideMenu()
    {
        menuPanel.SetActive(false);
        if (closeBackgroundButton != null) closeBackgroundButton.gameObject.SetActive(false);
        itemToDrop = null;
    }

    private void DropItem()
    {
        if (itemToDrop != null && itemToDrop.inventory != null)
        {
            // Smaže item z inventáře
            itemToDrop.inventory.RemoveItem(itemToDrop);
            
            // Pokud jsi vyhodil equipnutý item, musíme říct HUDu, aby ho přestal zobrazovat
            if (EquipmentHUD.instance != null) EquipmentHUD.instance.UpdateHUD();
        }
        HideMenu(); // Nakonec menu zavřeme
    }
}