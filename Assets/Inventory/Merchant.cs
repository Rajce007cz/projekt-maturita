using System.Collections.Generic; // TOTO JE NOVÉ A DŮLEŽITÉ
using UnityEngine;
using UnityEngine.InputSystem;

public class Merchant : MonoBehaviour
{
    [Header("Settings")]
    // ZMĚNA: Pole [] je pryč, teď je to List!
    public List<ItemData> itemsForSale; 

    [Header("Interaction")]
    public Key interactKey = Key.E; 
    
    private bool playerIsClose = false;
    private ShopManager shopManager;

    private void Start()
    {
        shopManager = FindObjectOfType<ShopManager>();
    }

    private void Update()
    {
        if (playerIsClose && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (shopManager == null)
            {
                shopManager = FindObjectOfType<ShopManager>();
            }

            if (shopManager != null && shopManager.shopPanel != null)
            {
                if (shopManager.shopPanel.activeSelf)
                {
                    shopManager.CloseShop();
                }
                else
                {
                    // Tady teď posíláme LIST, ne Pole
                    shopManager.OpenShop(itemsForSale);
                }
            }
            else
            {
                Debug.LogWarning("Merchant nemůže najít ShopManager nebo jeho panel! Je UI ve scéně?");
            }
        }
        
        if (shopManager != null && shopManager.shopPanel != null && shopManager.shopPanel.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            shopManager.CloseShop();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = false;
            if (shopManager != null) shopManager.CloseShop();
        }
    }
}