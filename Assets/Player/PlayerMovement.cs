using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI; 

public class PlayerMovement : MonoBehaviour
{
    [Header("Combat Reference")]
    public PlayerCombat combatScript;

    public float speed = 5f;
    private Rigidbody2D rb;
    private Animator animator;

    public float dashForce = 25f;
    public float dashDuration = 0.1f;
    private InputAction dashAction;
    private bool isDashing = false;

    [Header("Stamina System")]
    public float maxStamina = 100f;
    public float dashCost = 30f;
    public float regenerationRate = 20f;
    public float regenDelay = 2f; 
    
    private float currentStamina;
    private float lastStaminaConsumeTime; 

    [Header("UI Reference")]
    public Image staminaBarFill;

    public InputActionAsset controlsAsset;
    private InputAction moveAction;
    private Vector2 moveInput;

    [Header("State Control")]
    // Tohle můžeš přepínat zvenčí (např. z Timeline / Cutscene Manageru)
    public bool isInCutscene = false; 

    private void Awake()
    {
        var playerMap = controlsAsset.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
        dashAction = playerMap.FindAction("Dash");

        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += ctx => moveInput = Vector2.zero;
        moveAction.Enable();

        dashAction.performed += OnDash; 
        dashAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.Disable();

        dashAction.performed -= OnDash; 
        dashAction.Disable();
    }

    // Pomocná metoda pro zjištění, jestli je hráč zablokovaný
    private bool IsPlayerLocked()
    {
        bool inDialogue = false;
        // Kontrola, jestli existuje DialogueManager a jestli má zrovna aktivní panel
        if (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel.activeSelf)
        {
            inDialogue = true;
        }

        return isInCutscene || inDialogue;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        // Ignorovat vstupy, pokud je hráč zamčený
        if (IsPlayerLocked()) return;
        
        moveInput = ctx.ReadValue<Vector2>();
    }
    
    public bool TryConsumeStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            lastStaminaConsumeTime = Time.time; 
            UpdateStaminaUI();
            return true;
        }
        return false;
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        // Nemůžeš dashovat, když jsi v dialogu nebo cutscéně
        if (IsPlayerLocked()) return;

        if (!isDashing && TryConsumeStamina(dashCost))
        {
            StartCoroutine(DashCoroutine());
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStamina = maxStamina; 
        UpdateStaminaUI();
    }

    private void Update()
    {
        RegenerateStamina();
        
        // Vynucení Idle stavu, pokud se hráč zamkne za běhu
        if (IsPlayerLocked())
        {
            moveInput = Vector2.zero; // Vymaže uložený vstup
            rb.linearVelocity = Vector2.zero; // Okamžitě zastaví fyzikální pohyb
            
            if (animator != null)
            {
                animator.SetBool("IsMoving", false);
                animator.SetBool("IsDashing", false);
            }
        }
    }

    private void RegenerateStamina()
    {
        if (!isDashing && currentStamina < maxStamina && Time.time >= lastStaminaConsumeTime + regenDelay)
        {
            currentStamina += regenerationRate * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina); 
            UpdateStaminaUI();
        }
    }

    private void UpdateStaminaUI()
    {
        if (staminaBarFill != null)
        {
            staminaBarFill.fillAmount = currentStamina / maxStamina;
        }
    }

    private void FixedUpdate()
    {
        // Pokud jsme zamčeni (dialog/cutscéna), už s pohybem nic neděláme
        if (IsPlayerLocked()) return;

        if (combatScript != null && combatScript.isAttacking)
        {
            rb.linearVelocity = Vector2.zero; 
            
            if (animator != null) 
            {
                animator.SetBool("IsMoving", false); 
            }
            return; 
        }
        
        if (isDashing) return; 

        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
        
        bool isMoving = moveInput.x != 0 || moveInput.y != 0;
        if (animator != null)
        {
            animator.SetBool("IsMoving", isMoving);
        }

        if (moveInput.x < 0) 
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (moveInput.x > 0) 
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
    
    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        
        if (animator != null)
        {
            animator.SetBool("IsDashing", true);
        }
        
        float direction = transform.localScale.x;
        rb.linearVelocity = new Vector2(direction * dashForce, rb.linearVelocity.y);

        yield return new WaitForSeconds(dashDuration);

        if (moveInput == Vector2.zero)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        
        isDashing = false;
        
        if (animator != null)
        {
            animator.SetBool("IsDashing", false);
        }
    }

    public void UpgradeMaxStamina(float amount)
    {
        maxStamina += amount;
        currentStamina += amount; 
        
        if (staminaBarFill != null)
        {
            staminaBarFill.fillAmount = currentStamina / maxStamina;
        }
    }
}