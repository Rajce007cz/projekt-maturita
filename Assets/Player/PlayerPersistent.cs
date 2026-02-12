using UnityEngine;

public class PlayerPersistent : MonoBehaviour
{
    public static PlayerPersistent instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // TENTO ŘÁDEK PŘIDEJ: Objekt se okamžitě vypne, takže ho SpawnPoint nenajde!
            gameObject.SetActive(false); 
            
            // Unity ho pak v klidu dorazí na konci framu
            Destroy(gameObject); 
        }
    }
}