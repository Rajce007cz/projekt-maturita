using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerPotions : MonoBehaviour
{
    [Header("Input")]
    public Key consumeKey = Key.Q;

    [Header("Reference")]
    [Tooltip("Sem přetáhni v Editoru mřížku pro lektvar (tu malou 1x1 v inventáři)")]
    public InventoryGrid potionEquipGrid; 
    
    [Tooltip("Reference na hráče a jeho skripty")]
    public PlayerCombat playerCombat;
    public PlayerHealth playerHealth; 
    public PlayerMovement playerMovement; // Tady řešíš staminu

    private void Update()
    {
        if (Keyboard.current[consumeKey].wasPressedThisFrame)
        {
            ConsumePotion();
        }
    }

    private void ConsumePotion()
    {
        if (potionEquipGrid == null) 
        {
            Debug.LogError("Nemáš přiřazený potionEquipGrid ve skriptu PlayerPotions!");
            return;
        }

        // Zkusíme najít lektvar v mřížce (projede celý slot)
        Item potionItem = null;
        for (int x = 0; x < potionEquipGrid.gridSize.x; x++)
        {
            for (int y = 0; y < potionEquipGrid.gridSize.y; y++)
            {
                if (potionEquipGrid.items[x, y] != null)
                {
                    potionItem = potionEquipGrid.items[x, y];
                    break;
                }
            }
        }

        if (potionItem == null || potionItem.data == null)
        {
            Debug.Log("Nemáš vybavený žádný lektvar v Equip slotu!");
            return;
        }

        ItemData data = potionItem.data;
        bool potionUsed = false;

        // Aplikace efektu podle typu lektvaru
        switch (data.potionType)
        {
            case PotionType.HealSmall:
                if (playerHealth != null)
                {
                    playerHealth.AddHealth(50);
                    Debug.Log("Vypit Malý Heal! +50 HP");
                    potionUsed = true;
                }
                break;

            case PotionType.HealBig:
                if (playerHealth != null)
                {
                    playerHealth.AddHealth(100);
                    Debug.Log("Vypit Velký Heal! +100 HP");
                    potionUsed = true;
                }
                break;

            case PotionType.StaminaBoost:
                if (playerMovement != null)
                {
                    StartCoroutine(StaminaBuffRoutine(data.buffDuration));
                    potionUsed = true;
                }
                break;

            case PotionType.StrengthBoost:
                if (playerCombat != null)
                {
                    StartCoroutine(StrengthBuffRoutine(data.buffDuration));
                    potionUsed = true;
                }
                break;
                
            case PotionType.None:
                Debug.LogWarning("Tento lektvar nemá nastavený žádný Potion Type v ItemData!");
                break;
        }

        // Pokud jsme lektvar úspěšně vypili, zničíme ho
        if (potionUsed)
        {
            // Smazání z dat mřížky
            potionEquipGrid.items[potionItem.indexPosition.x, potionItem.indexPosition.y] = null;
            // Zničení obrázku v UI
            Destroy(potionItem.gameObject);
            
            // Aktualizace zrcadlení na HUD
            if (EquipmentHUD.instance != null)
            {
                EquipmentHUD.instance.UpdateHUD();
            }
        }
    }

    // --- ČASOVAČE PRO BUFFY (Coroutiny) ---

    private IEnumerator StaminaBuffRoutine(float duration)
    {
        Debug.Log("Stamina boost aktivní (2x zrychlení regenereace)!");
        
        // Zrychlíme regeneraci v tvém PlayerMovement
        playerMovement.regenerationRate *= 1.5f;
        
        yield return new WaitForSeconds(duration); 
        
        // Vrátíme ji zpět
        playerMovement.regenerationRate /= 1.5f;
        
        Debug.Log("Stamina boost vypršel.");
    }

    private IEnumerator StrengthBuffRoutine(float duration)
    {
        Debug.Log("Strength boost aktivní (1.5x damage)!");
        
        playerCombat.damageMultiplier *= 1.5f; 
        
        yield return new WaitForSeconds(duration); 
        
        playerCombat.damageMultiplier /= 1.5f; 
            
        Debug.Log("Strength boost vypršel.");
    }
}