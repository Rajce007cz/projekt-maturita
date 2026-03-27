using UnityEngine;

public class Quest_BossBarrier : MonoBehaviour
{
    [Header("Nastavení bariéry")]
    public string targetBossID = "ForestBoss"; // Jméno bosse, kterého musíš zabít
    public GameObject invisibleWall; // Collider bariéry

    [Header("Dialogy NPC")]
    public DialogueData warningDialogue; // "Oblast je nebezpečná!"
    public DialogueData clearDialogue;   // "Díky za zabití bosse, můžeš projít." (volitelné)

    private bool isBossDead = false;

    private void Start()
    {
        // Zapneme bariéru
        if (invisibleWall != null)
            invisibleWall.SetActive(true);

        // Přihlásíme se k odběru úmrtí bossů
        QuestManager.Instance.OnBossDefeated += HandleBossDeath;
    }

    private void HandleBossDeath(string defeatedBossID)
    {
        // Zkontrolujeme, zda zemřel ten správný boss
        if (defeatedBossID == targetBossID)
        {
            isBossDead = true;
            if (invisibleWall != null)
            {
                invisibleWall.SetActive(false); // Zničíme/vypneme bariéru
            }
            Debug.Log("Bariéra byla zničena, cesta je volná.");
        }
    }

    // Tuto metodu zavolej, když hráč klikne/zmáčkne 'E' na NPC před bariérou
    public void InteractWithNPC()
    {
        if (!isBossDead)
        {
            // Pustí varovný dialog (využívá tvůj existující DialogueManager)
            DialogueManager.Instance.StartDialogue(warningDialogue);
        }
        else
        {
            // Pokud je boss mrtvý a máme dialog, pustíme ho
            if (clearDialogue != null)
            {
                DialogueManager.Instance.StartDialogue(clearDialogue);
            }
        }
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnBossDefeated -= HandleBossDeath;
        }
    }
}