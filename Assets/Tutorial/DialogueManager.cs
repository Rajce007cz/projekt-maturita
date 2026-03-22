using UnityEngine;
using TMPro; // Requires TextMeshPro
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem; // <-- Added the New Input System namespace

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    private Queue<string> sentences;
    private NPC_Guide currentNPC;
    
    // State variables
    private bool isDialogueActive = false;
    private bool isTyping = false;
    private string currentSentence;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        sentences = new Queue<string>();
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (isDialogueActive)
        {
            bool inputDetected = false;

            // 1. Check Mouse (Left Click)
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                inputDetected = true;
            }

            // 2. Check Keyboard (E, Space, Enter)
            if (Keyboard.current != null)
            {
                if (Keyboard.current.eKey.wasPressedThisFrame || 
                    Keyboard.current.spaceKey.wasPressedThisFrame || 
                    Keyboard.current.enterKey.wasPressedThisFrame)
                {
                    inputDetected = true;
                }
            }

            // 3. Process the input
            if (inputDetected)
            {
                if (isTyping)
                {
                    FinishSentenceInstantly();
                }
                else
                {
                    DisplayNextSentence();
                }
            }
        }
    }

    public void StartDialogue(DialogueData data)
    {
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        sentences.Clear();

        currentNPC = FindObjectOfType<NPC_Guide>();

        foreach (DialogueLine line in data.lines)
        {
            nameText.text = line.speakerName; 
            sentences.Enqueue(line.text);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentSentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentSentence));
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";
        
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }
        
        isTyping = false;
    }

    private void FinishSentenceInstantly()
    {
        StopAllCoroutines();
        dialogueText.text = currentSentence;
        isTyping = false;
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);

        // Zkusíme najít původního průvodce (tvůj starý kód)
        NPC_Guide guideNPC = FindObjectOfType<NPC_Guide>();
        if (guideNPC != null)
        {
            guideNPC.OnTutorialStepComplete();
        }

        // PŘIDÁNO: Zkusíme najít zadavatele úkolu a spustit počítání duší
        NPC_QuestGiver questNPC = FindObjectOfType<NPC_QuestGiver>();
        if (questNPC != null)
        {
            questNPC.OnDialogueFinished();
        }
    }
}