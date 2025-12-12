using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI; // Přidáno pro práci s UI (Image)

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Animator animator;

    [Header("Dash Settings")]
    public float dashForce = 25f;
    public float dashDuration = 0.1f;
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
    private InputAction dashAction;
    private Vector2 moveInput;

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

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        if (!isDashing && TryConsumeStamina(dashCost))
        {
            StartCoroutine(DashCoroutine());
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Inicializace staminy při startu hry
        currentStamina = maxStamina; 
        UpdateStaminaUI();
    }

    private void Update()
    {
        RegenerateStamina();
    }

    private void FixedUpdate()
    {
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
        
        float direction = transform.localScale.x;
        rb.linearVelocity = new Vector2(direction * dashForce, rb.linearVelocity.y);

        yield return new WaitForSeconds(dashDuration);

        if (moveInput == Vector2.zero)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        
        isDashing = false;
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

    private void RegenerateStamina()
    {
        // Regeneruje pouze pokud nedashujeme, stamina není plná a uplynul delay od posledního dashe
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