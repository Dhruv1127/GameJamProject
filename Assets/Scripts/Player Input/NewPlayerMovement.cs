using UnityEngine;

public class NewPlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 5f;
    public float jumpForce = 5f;

    public int jumpCount = 0;
    public int maxJumpCount = 1;

    private Vector2 moveInput;
    private PlayerController inputActions;
    private bool wasGrounded;
    public Vector2 CurrentMoveInput => moveInput;

    [SerializeField] private LayerMask groundLayer;

    // World Swap
    public WorldSwap worldSwap;   // reference script

    // Start is called before the first frame update
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new PlayerController();
        jumpCount = 0; // Initialize jumps

        // Enable Inputs
        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        inputActions.Player.Jump.performed += ctx => Jump();

        // If you have an Interact action in your Input Actions, bind it here:
        inputActions.Player.Intraction.performed += ctx => Interact();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        // Swap Worlds (Shift / E)
        /*if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.E))
        {
            worldSwap.ToggleWorld();
        }*/

        /*// Reset jump count when grounded
        if (IsGrounded())
            jumpCount = 0;*/

        bool grounded = IsGrounded();

        // Reset jump count only when landing
        if (grounded && !wasGrounded)
        {
            Debug.Log("Landed: Resetting jump count");
            jumpCount = 0;
        }

        wasGrounded = grounded;
    }
    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Vector3 moveDirection = new(moveInput.x, 0f, moveInput.y);
        moveDirection.Normalize();

        if (Mathf.Abs(moveDirection.x) < 0.01f) moveDirection.x = 0f;
        if (Mathf.Abs(moveDirection.z) < 0.01f) moveDirection.z = 0f;

        rb.linearVelocity = new Vector3(moveDirection.x * speed, rb.linearVelocity.y, moveDirection.z * speed);

        // Rotate player to face movement direction
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.2f);
        }
    }

    void Jump()
    {
        if(jumpCount >= maxJumpCount){
            Debug.LogWarning("Max jump count reached");
            return;
        }

        if (jumpCount < maxJumpCount)
        {
            jumpCount++;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }

    void Interact()
    {
        worldSwap.ToggleWorld();
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.0f, groundLayer);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * 1.0f);
    }
}
