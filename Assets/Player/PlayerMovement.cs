using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections; // Přidáno zpět kvůli Coroutině pro Dash

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Animator animator;

    [Header("Dash Settings")]
    public float dashForce = 25f;
    public float dashDuration = 0.1f;
    private bool isDashing = false;

    public InputActionAsset controlsAsset;
    private InputAction moveAction;
    private InputAction dashAction;
    private Vector2 moveInput;

    private void Awake()
    {
        var playerMap = controlsAsset.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
        dashAction = playerMap.FindAction("Dash"); // Připojení akce Dash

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
        // Spustí dash pouze pokud už zrovna nedashujeme
        if (!isDashing)
        {
            StartCoroutine(DashCoroutine());
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Pokud zrovna dashujeme, ignorujeme normální pohyb, aby se fyzika nehádala
        if (isDashing) return; 

        // Fyzikální pohyb hráče
        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
        
        // Animace chůze
        bool isMoving = moveInput.x != 0 || moveInput.y != 0;
        if (animator != null)
        {
            animator.SetBool("IsMoving", isMoving);
        }

        // Otáčení postavy podle směru pohybu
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
        
        // Dashujeme do směru, kam je postava momentálně natočená (pomocí localScale.x)
        float direction = transform.localScale.x;
        rb.linearVelocity = new Vector2(direction * dashForce, rb.linearVelocity.y);

        // Počkáme po zadanou dobu dashe
        yield return new WaitForSeconds(dashDuration);

        // Pokud po dashi hráč nedrží šipky pro pohyb, zastavíme ho, ať neklouže jako na ledě
        if (moveInput == Vector2.zero)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        
        isDashing = false;
    }
}