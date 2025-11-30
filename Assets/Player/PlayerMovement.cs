using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Animator animator;

    public InputActionAsset controlsAsset;
    private InputAction moveAction;
    private Vector2 moveInput;

    private void Awake()
    {
        var playerMap = controlsAsset.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");

        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += ctx => moveInput = Vector2.zero;
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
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
}