using UnityEngine;
using TMPro;

public class PlayerSouls : MonoBehaviour
{
    [Header("Nastavení")]
    public int currentSouls = 50;
    // DŮLEŽITÉ: Musí být přiřazen Prefab z Project okna!
    public GameObject SoulsDropPrefab; 

    [Header("UI HUD Reference")]
    public TextMeshProUGUI hudSoulsText;

    private GameObject currentSoulsDrop;

    private void Start()
    {
        UpdateSoulsUI();
    }

    public void AddSouls(int amount)
    {
        currentSouls += amount;
        UpdateSoulsUI();

        // PŘIDÁNO: Oznámíme QuestManageru, že hráč získal duše (a kolik)
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.NotifySoulsCollected(amount);
        }
    }

    public bool SpendSouls(int amount)
    {
        if (currentSouls >= amount)
        {
            currentSouls -= amount;
            UpdateSoulsUI();
            return true;
        }
        return false;
    }

    public void UpdateSoulsUI()
    {
        if (hudSoulsText != null)
        {
            hudSoulsText.text = "Souls: " + currentSouls.ToString();
        }
    }

    // --- NEPRŮSTŘELNÁ VERZE dropování duší ---
    public void DropSoulsOnDeath()
    {
        // 1. NEJPRVE ZNIČÍME STARÉ DUŠE NA MAPĚ (pokud nějaké jsou).
        // Tímto pravidlem hráč navždy přijde o staré duše, když umře cestou k nim.
        if (currentSoulsDrop != null)
        {
            Destroy(currentSoulsDrop);
            currentSoulsDrop = null; // Vymažeme referenci z paměti
            Debug.Log("Předchozí ztracené duše byly navždy zničeny.");
        }

        // 2. Měl hráč u sebe nějaké duše v momentě této smrti?
        // Pokud ne (má 0), nechceme spawnovat na zem prázdný objekt.
        if (currentSouls <= 0)
        {
            Debug.Log("Hráč zemřel s 0 dušemi. Žádný nový objekt se nespawne.");
            return; 
        }

        // 3. POKUD MĚL DUŠE (> 0), VYTVOŘÍME NOVÝ OBJEKT
        if (SoulsDropPrefab == null)
        {
            Debug.LogError("!!! CHYBA V INSPECTORU (Hráč): Ve skriptu 'PlayerSouls' nemáš v políčku 'Dropped Souls Prefab' nic přiřazeno!");
            currentSouls = 0;
            UpdateSoulsUI();
            return;
        }

        try
        {
            // Spawneme nové duše na místě smrti
            currentSoulsDrop = Instantiate(SoulsDropPrefab, transform.position, Quaternion.identity);
            
            // Předáme jim aktuální počet
            SoulsDrop droppedScript = currentSoulsDrop.GetComponent<SoulsDrop>();
            if (droppedScript != null)
            {
                droppedScript.soulsInside = currentSouls;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"!!! CHYBA při spawnování duší: {e.Message}");
        }

        // 4. Vynulování duší hráče
        currentSouls = 0;
        UpdateSoulsUI();
        
        Debug.Log("<color=green>Nové duše úspěšně vyhozeny na mapu a vynulovány na hráči.</color>");
    }
}