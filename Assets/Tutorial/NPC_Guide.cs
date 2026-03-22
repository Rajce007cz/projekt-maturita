using UnityEngine;

public class NPC_Guide : MonoBehaviour
{
    // Updated states exactly as requested, plus 'Following' to move between them
    public enum TutorialState
    {
        InitialFlight,
        MovementTutorial,
        Following,
        InventoryAndShopTutorial,
        CombatTutorial,
        CampfireTutorial,
        FlyingAway
    }

    [Header("General Settings")]
    public TutorialState currentState;
    public Transform player;

    [Header("First Dialogue")]
    public DialogueData firstDialogueData; // Sem v Editoru přetáhneš ten text o pohybu

    [Header("Flight Settings")]
    public float flySpeed = 10f;
    public float flyAwaySpeed = 8f;
    public Vector2 targetBehindPlayerOffset = new Vector2(-2f, 1.5f);
    public Vector2 finalExitPoint; // Set this far outside the camera view (např. Y = 50)

    [Header("Floating Effect")]
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;

    private float initialY;

    void Start()
    {
        initialY = transform.position.y;
        currentState = TutorialState.InitialFlight;
    }

    void Update()
    {
        switch (currentState)
        {
            case TutorialState.InitialFlight:
                FlyInLogic();
                break;
            
            case TutorialState.Following:
                FollowLogic();
                break;
            
            // All these specific tutorial states share the same hovering behavior
            case TutorialState.MovementTutorial:
            case TutorialState.InventoryAndShopTutorial:
            case TutorialState.CombatTutorial:
            case TutorialState.CampfireTutorial:
                TalkingLogic();
                break;
            
            case TutorialState.FlyingAway:
                FlyAwayLogic();
                break;
        }
    }

    private void FlyInLogic()
    {
        Vector2 targetPosition = (Vector2)player.position + targetBehindPlayerOffset;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, flySpeed * Time.deltaTime);

        // Když doletí k hráči
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            currentState = TutorialState.MovementTutorial;
            
            // OPRAVA 1: Zafixujeme novou Y pozici u hráče, aby se duch neteleportoval zpět nahoru
            initialY = transform.position.y; 

            // OPRAVA 2: Automaticky spustíme první dialog o pohybu
            if (DialogueManager.Instance != null && firstDialogueData != null)
            {
                DialogueManager.Instance.StartDialogue(firstDialogueData);
            }
        }
    }

    private void FollowLogic()
    {
        // Smoothly follow the player's X position
        float targetX = player.position.x + targetBehindPlayerOffset.x;
        Vector2 targetPos = new Vector2(targetX, initialY);
        transform.position = Vector2.MoveTowards(transform.position, targetPos, flySpeed * Time.deltaTime);

        HoverEffect();
    }

    private void TalkingLogic()
    {
        // NPC stays in its current X position but continues to hover on Y
        HoverEffect();
    }

    private void FlyAwayLogic()
    {
        transform.position = Vector2.MoveTowards(transform.position, finalExitPoint, flyAwaySpeed * Time.deltaTime);
        HoverEffect();

        if (Vector2.Distance(transform.position, finalExitPoint) < 0.1f)
        {
            Destroy(gameObject);
        }
    }

    private void HoverEffect()
    {
        // Creates the smooth up-and-down floating motion
        float newY = initialY + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector2(transform.position.x, newY);
    }

    // Call this from your DialogueManager or Quest System when a section is done
    public void OnTutorialStepComplete()
    {
        // If we just finished the final campfire tutorial, it's time to leave
        if (currentState == TutorialState.CampfireTutorial)
        {
            currentState = TutorialState.FlyingAway;
        }
        else
        {
            // Otherwise, resume following the player to the next trigger zone
            currentState = TutorialState.Following;
        }
    }
}