using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MapUIManager : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject mapPanel; // Celý panel s mapou
    public RectTransform playerIcon;
    public RectTransform deathIcon;
    
    // Pole pro všechna ohniště v TÉTO scéně
    public MapIconCampfire[] sceneCampfires; 

    [Header("Nastavení kalibrace mapy")]
    public Transform worldCenter; // Prázdný objekt uprostřed tvého levelu
    public float mapScaleFactor = 10f; // Jak moc se world pozice zmenší na mapě

    private Transform playerTransform;

    private void Start()
    {
        mapPanel.SetActive(false);
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    private void Update()
    {
        // Otevření / zavření mapy na M
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            ToggleMap();
        }

        // Pokud je mapa otevřená, aktualizujeme pozici hráče
        if (mapPanel.activeSelf && playerTransform != null)
        {
            UpdateIconPosition(playerIcon, playerTransform.position);
        }
    }

    private void ToggleMap()
    {
        bool isActive = !mapPanel.activeSelf;
        mapPanel.SetActive(isActive);

        if (isActive)
        {
            RefreshMapData();
        }
    }

    private void RefreshMapData()
    {
        // 1. Zobrazení značky smrti
        if (MapDataTracker.Instance.hasDeathMarker && MapDataTracker.Instance.lastDeathScene == SceneManager.GetActiveScene().name)
        {
            deathIcon.gameObject.SetActive(true);
            UpdateIconPosition(deathIcon, MapDataTracker.Instance.lastDeathPosition);
        }
        else
        {
            deathIcon.gameObject.SetActive(false); // Umřel v jiné scéně
        }

        // 2. Zobrazení ohnišť
        foreach (var campIcon in sceneCampfires)
        {
            // Pokud je ID tohoto ohniště v seznamu objevených, ukaž ho
            if (MapDataTracker.Instance.discoveredCampfires.Contains(campIcon.campfireID))
            {
                campIcon.iconRect.gameObject.SetActive(true);
            }
            else
            {
                campIcon.iconRect.gameObject.SetActive(false);
            }
        }
    }

    // Převod pozice ze světa do UI mapy
    private void UpdateIconPosition(RectTransform icon, Vector3 worldPos)
    {
        if (worldCenter == null) return;

        // Vypočítá vzdálenost od středu světa a vynásobí ji měřítkem mapy
        Vector2 offset = new Vector2(worldPos.x - worldCenter.position.x, worldPos.y - worldCenter.position.y);
        icon.anchoredPosition = offset * mapScaleFactor;
    }
}

// Pomocná třída pro propojení UI ikonky s konkrétním ID ohniště
[System.Serializable]
public class MapIconCampfire
{
    public string campfireID;
    public RectTransform iconRect;
}