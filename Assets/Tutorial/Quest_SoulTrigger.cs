using UnityEngine;

public class Quest_SoulTrigger : MonoBehaviour
{
    [Header("Nastavení úkolu")]
    public int requiredSouls = 50;
    public GameObject bossToActivate; // Boss, který se má zapnout

    [Header("Dialogy NPC")]
    public DialogueData startDialogue;      // "Přines mi 50 duší a probudím bosse."
    public DialogueData progressDialogue;   // "Zatím jich nemáš dost, hledej dál."
    public DialogueData completedDialogue;  // "Výborně, boss je vzhůru!"

    [Header("Stav úkolu (Pro kontrolu v Editoru)")]
    public bool isQuestActive = false;
    public bool isQuestCompleted = false;
    public int soulsCollectedForQuest = 0;

    private void Start()
    {
        // Ujistíme se, že boss na začátku spí
        if (bossToActivate != null)
            bossToActivate.SetActive(false);

        // Začneme poslouchat QuestManager
        QuestManager.Instance.OnSoulsCollected += HandleSoulsCollected;
    }

    private void HandleSoulsCollected(int amount)
    {
        // Počítáme duše jen tehdy, když úkol běží
        if (!isQuestActive || isQuestCompleted) return;

        soulsCollectedForQuest += amount;
        Debug.Log($"Postup úkolu: {soulsCollectedForQuest} / {requiredSouls}");

        if (soulsCollectedForQuest >= requiredSouls)
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        isQuestActive = false;
        isQuestCompleted = true;
        
        // Probudíme bosse
        if (bossToActivate != null)
        {
            bossToActivate.SetActive(true);
        }
        Debug.Log("Úkol s dušemi splněn! Boss je aktivní.");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!isQuestActive && !isQuestCompleted)
            {
                // 1. FÁZE: Hráč přišel poprvé. NPC mu zadá úkol.
                if (DialogueManager.Instance != null && startDialogue != null)
                    DialogueManager.Instance.StartDialogue(startDialogue);
                
                isQuestActive = true; // Odteď se sebrané duše počítají do úkolu
            }
            else if (isQuestActive && !isQuestCompleted)
            {
                // 2. FÁZE: Úkol už běží, ale hráč ještě nenasbíral dost.
                if (DialogueManager.Instance != null && progressDialogue != null)
                    DialogueManager.Instance.StartDialogue(progressDialogue);
            }
            else if (isQuestCompleted)
            {
                // 3. FÁZE: Úkol je hotov.
                if (DialogueManager.Instance != null && completedDialogue != null)
                    DialogueManager.Instance.StartDialogue(completedDialogue);
            }
        }
    }

    private void OnDestroy()
    {
        // Správný úklid eventů
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnSoulsCollected -= HandleSoulsCollected;
        }
    }
}