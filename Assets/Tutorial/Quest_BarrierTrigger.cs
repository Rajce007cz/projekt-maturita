using UnityEngine;

public class Quest_BarrierTrigger : MonoBehaviour
{
    [Header("Nastavení úkolu")]
    public string targetBossID = "ForestBoss"; // ID bosse, kterého musíme zabít
    public GameObject solidInvisibleWall;      // Zeď (Collider), přes kterou hráč fyzicky neprojde

    [Header("Dialogy")]
    public DialogueData warningDialogue; // "Tam nechoď, je tam boss!"
    public DialogueData clearDialogue;   // "Díky, cesta je volná."

    private bool isBossDead = false;

    private void Start()
    {
        // Ujistíme se, že zeď na začátku blokuje cestu
        if (solidInvisibleWall != null)
        {
            solidInvisibleWall.SetActive(true);
        }

        // Posloucháme, jestli náhodou nezemře boss
        QuestManager.Instance.OnBossDefeated += HandleBossDeath;
    }

    private void HandleBossDeath(string deadBossID)
{
    // 1. Zjistíme, jestli bariéra vůbec zaznamenala nějakou smrt
    Debug.Log($"[Bariéra] Slyším, že zemřel boss s ID: '{deadBossID}'. Já čekám na: '{targetBossID}'");

    if (deadBossID == targetBossID)
    {
        isBossDead = true;
        
        // 2. Zjistíme, jestli se ID shodují
        Debug.Log("[Bariéra] ID se shodují! Jdu vypnout pevnou zeď."); 
        
        if (solidInvisibleWall != null)
        {
            solidInvisibleWall.SetActive(false); 
        }
        else
        {
            // 3. Zjistíme, jestli nechybí reference v Inspectoru
            Debug.LogError("[Bariéra] CHYBA! Nemám v Inspectoru přiřazenou Solid Invisible Wall!"); 
        }
    }
}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("NĚCO VSTOUPILO DO BARIÉRY: " + collision.gameObject.name);
        if (collision.CompareTag("Player"))
        {
            if (!isBossDead)
            {
                // 1. BOSS ŽIJE: Hráč se pokusil projít. Spustíme varování.
                if (DialogueManager.Instance != null && warningDialogue != null)
                {
                    DialogueManager.Instance.StartDialogue(warningDialogue);
                }
                
                // POZOR: Tady trigger NEZNIČÍME. Hráč se může vrátit a zkusit to znovu.
            }
            else
            {
                // 2. BOSS JE MRTVÝ: Hráč tudy prochází poprvé od zabití bosse.
                if (DialogueManager.Instance != null && clearDialogue != null)
                {
                    DialogueManager.Instance.StartDialogue(clearDialogue);
                }

                // Cesta je volná, text jsme přehráli, takže trigger NAFURT ZNIČÍME.
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        // Úklid, aby nám v paměti nezůstaly staré eventy
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnBossDefeated -= HandleBossDeath;
        }
    }
}