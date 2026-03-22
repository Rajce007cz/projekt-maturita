using UnityEngine;

public class FixUIFlip : MonoBehaviour
{
    private Vector3 originalLocalScale;

    private void Start()
    {
        // Zapamatujeme si původní velikost HP baru
        originalLocalScale = transform.localScale;
    }

    private void LateUpdate()
    {
        // 1. Ochrana proti Scale (Pokud se nepřítel překlopil do mínusu)
        Vector3 newScale = originalLocalScale;
        if (transform.parent != null && transform.parent.localScale.x < 0)
        {
            // Pokud je rodič v mínusu, my půjdeme taky do mínusu, čímž se to vyruší (mínus a mínus dává plus)
            newScale.x = -originalLocalScale.x;
        }
        transform.localScale = newScale;

        // 2. Ochrana proti Rotaci (Pokud nepřítele otáčíš změnou úhlů)
        transform.rotation = Quaternion.identity; 
    }
}