using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [Header("Tutorial Settings")]
    public NPC_Guide.TutorialState stateToTrigger; // Vybereš z roletky v Editoru
    public DialogueData dialogueForThisSection;    // Vložíš soubor s textem
    public bool destroyAfterUse = true;            // Zničí trigger po spuštění

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object entering the trigger is the Player
        if (collision.CompareTag("Player"))
        {
            // 1. Change the NPC's state
            NPC_Guide npc = FindObjectOfType<NPC_Guide>();
            if (npc != null)
            {
                npc.currentState = stateToTrigger;
            }

            // 2. Send the dialogue to the Manager
            if (DialogueManager.Instance != null && dialogueForThisSection != null)
            {
                DialogueManager.Instance.StartDialogue(dialogueForThisSection);
            }

            // 3. Destroy the invisible trigger box so it doesn't fire again
            if (destroyAfterUse)
            {
                Destroy(gameObject);
            }
        }
    }
}