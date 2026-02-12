using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("Tohle jméno se MUSÍ shodovat s 'Exit Name' ve dveřích, ze kterých hráč přišel")]
    public string spawnName; 

    void Start()
    {
        // Když se scéna načte, zeptáme se: "Je tohle ten bod, kam měl hráč přijít?"
        if (Exit.targetExitName == spawnName)
        {
            // Najdeme hráče ve scéně (nezapomeň, že hráč musí mít Tag "Player")
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            
            if (player != null)
            {
                // Přesuneme hráče na pozici tohoto Spawn Pointu
                player.transform.position = transform.position;
            }
        }
    }
}