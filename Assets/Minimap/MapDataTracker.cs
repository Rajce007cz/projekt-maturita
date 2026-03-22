using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MapDataTracker : MonoBehaviour
{
    public static MapDataTracker Instance { get; private set; }

    [Header("Uložená data mapy")]
    public List<string> discoveredCampfires = new List<string>();
    
    public Vector3 lastDeathPosition;
    public string lastDeathScene; // Abychom věděli, ve které scéně umřel
    public bool hasDeathMarker = false;

    private void Awake()
    {
        // Klasický Singleton, který přežije změnu scény
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Tento objekt se nikdy nezničí
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Zavoláme, když hráč objeví ohniště
    public void DiscoverCampfire(string campfireID)
    {
        if (!discoveredCampfires.Contains(campfireID))
        {
            discoveredCampfires.Add(campfireID);
            Debug.Log("Ohniště objeveno a zapsáno do mapy: " + campfireID);
        }
    }

    // Zavoláme ze skriptu hráče při smrti
    public void RecordDeath(Vector3 deathPos)
    {
        lastDeathPosition = deathPos;
        lastDeathScene = SceneManager.GetActiveScene().name;
        hasDeathMarker = true;
        Debug.Log("Smrt zaznamenána na mapu v pozici: " + deathPos);
    }
}