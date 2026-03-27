using UnityEngine;

public class NPC_QuestGiver : MonoBehaviour
{
    public DialogueData questDialogue; // Tvůj scriptable object s textem
    public Quest_SoulCollection questScript; // Odkaz na skript s úkolem

    public void StartInteraction()
    {
        // Spustí dialog z tvého DialogueManagera
        DialogueManager.Instance.StartDialogue(questDialogue);
        
        // Pokud chceš, aby úkol začal HNED při startu dialogu:
        // questScript.StartQuest(); 
    }

    // Tuto funkci můžeš zavolat z DialogueManager.EndDialogue() 
    // nebo ji napojit přes UnityEvent, pokud si ho do DialogueManagera přidáš
    public void OnDialogueFinished()
    {
        // Počítání duší začíná právě TEĎ
        if (questScript != null && !questScript.isQuestActive)
        {
            questScript.StartQuest();
        }
    }
}