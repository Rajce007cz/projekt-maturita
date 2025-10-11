using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    public InputActionAsset controlsAsset;
    private InputAction moveAction;
    private Vector2 moveInput;

    private void Awake()
    {
        var playerMap = controlsAsset.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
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
        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
    }
}