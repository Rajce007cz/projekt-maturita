using UnityEngine;

public class SceneSpawnPoint : MonoBehaviour
{
    [Header("Nastavení")]
    public bool isDefaultSpawn = true; // Zda se má tento bod stát respawnem hned po načtení scény
    public bool movePlayerHereOnStart = false; // Zapni, pokud chceš hráče na tento bod rovnou i teleportovat při spuštění scény

    private void Start()
    {
        // Start se zavolá automaticky hned po načtení (nebo spuštění) scény
        if (isDefaultSpawn)
        {
            SetAsRespawn();
        }
    }

    public void SetAsRespawn()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                // Přepíše starý respawn z předchozí scény (nebo starého ohniště) na tuto pozici
                health.SetRespawnPoint(transform.position);
                
                // Volitelná pomůcka: teleportuje hráče sem (dobré pro testování nebo tvrdé přechody scén)
                if (movePlayerHereOnStart)
                {
                    player.transform.position = transform.position;
                }
                
                Debug.Log($"<color=cyan>Defaultní respawn pro tuto scénu byl nastaven na: {gameObject.name}</color>");
            }
        }
        else
        {
            Debug.LogWarning("SceneSpawnPoint nenašel hráče! Má hráč tag 'Player'?");
        }
    }
}