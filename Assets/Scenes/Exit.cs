using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    public string sceneToLoad;
    public string exitName; 
    public static string targetExitName;

    [Header("Zámek na bosse")]
    [Tooltip("Zaškrtni, pokud se má čekat na zabití bosse")]
    public bool zamcenoZaBossem = false;
    
    [Tooltip("Sem přetáhni objekt Bosse z okna Hierarchy")]
    public GameObject boss; // Dveře budou sledovat tento objekt

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // --- NOVÁ ČÁST PRO BOSSE ---
            if (zamcenoZaBossem)
            {
                // Pokud boss pořád existuje (nebyl zničen) a je aktivní
                if (boss != null && boss.activeInHierarchy)
                {
                    Debug.Log("Dveře jsou zamčené! Musíš nejdřív porazit bosse.");
                    // Tady můžeš později přidat třeba text na obrazovku "Dveře jsou zamčené!"
                    
                    return; // Příkaz "return" okamžitě ukončí kód, takže se scéna nenačte!
                }
            }
            // ---------------------------

            // Původní kód pro přesun, který se spustí jen když boss nežije (nebo dveře nejsou zamčené)
            targetExitName = exitName;
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}