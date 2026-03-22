using UnityEngine;
using UnityEngine.InputSystem;

public class Campfire : MonoBehaviour
{
    [Header("Map Settings")]
    public string campfireID;
    [Header("Interaction")]
    public Key interactKey = Key.E; 
    
    [Header("Respawn Nastavení")]
    // Tady si v Inspectoru můžeš nastavit posun. Defaultně X=0, Y=2, Z=0.
    public Vector3 spawnOffset = new Vector3(0.5f, 1f, 0f); 

    private bool playerIsClose = false;
    private UpgradeManager upgradeManager;

    private void Start()
    {
        upgradeManager = FindObjectOfType<UpgradeManager>();
    }

    private void Update()
    {
        if (playerIsClose && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (upgradeManager == null)
            {
                upgradeManager = FindObjectOfType<UpgradeManager>();
            }

            if (upgradeManager != null && upgradeManager.upgradePanel != null)
            {
                if (upgradeManager.upgradePanel.activeSelf)
                {
                    upgradeManager.CloseUpgradeMenu();
                }
                else
                {
                    upgradeManager.OpenUpgradeMenu();
                    
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null)
                    {
                        // --- ZMĚNA JE TADY ---
                        // Vezmeme pozici ohniště a přičteme k ní tvůj offset
                        Vector3 finalRespawnPos = transform.position + spawnOffset;
                        
                        player.GetComponent<PlayerHealth>().SetRespawnPoint(finalRespawnPos);
                        Debug.Log("Checkpoint uložen! Hráč se oživí na pozici: " + finalRespawnPos);
                    }
                }
            }
        }

        if (upgradeManager != null && upgradeManager.upgradePanel != null && 
            upgradeManager.upgradePanel.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            upgradeManager.CloseUpgradeMenu();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            playerIsClose = true;
            
            // PŘIDÁNO: Když hráč projde kolem ohniště, odhalí se na mapě
            if (MapDataTracker.Instance != null)
            {
                MapDataTracker.Instance.DiscoverCampfire(campfireID);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = false;
            if (upgradeManager != null) upgradeManager.CloseUpgradeMenu();
        }
    }
}