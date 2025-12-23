using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 5f;
    public float jumpForce = 5f;

    public int jumpCount = 0;
    public int maxJumpCount = 1;

    private float horizontalInput;
    private float verticalInput;
    private Vector3 movedirection;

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
        //inputActions.Player.Intraction.performed += ctx => Interact();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Game Starts");
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // horizontalInput = Input.GetAxis("Horizontal");
        // verticalInput = Input.GetAxis("Vertical");
        // movedirection = new Vector3(horizontalInput, 0, verticalInput);
        // By Translate
        // transform.Translate(movedirection * speed * Time.deltaTime);

        // By transform position
        // transform.position += movedirection * speed * Time.deltaTime;

        // Swap Worlds (Shift / E)
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.E))
        {
            worldSwap.ToggleWorld();
        }
    }

    private void FixedUpdate()
    {
        // rb.linearVelocity = movedirection * speed;
        // rb.MovePosition(transform.position + speed * Time.fixedDeltaTime * movedirection);

        Move();
    }

    void Move()
    {
        // Convert input to camera-relative directions
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = camForward * moveInput.y + camRight * moveInput.x;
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
        bool grounded = IsGrounded();

        // Reset jump count only when landing
        if (grounded && !wasGrounded)
        {
            jumpCount = 0;
        }

        if (jumpCount < maxJumpCount)
        {
            jumpCount++;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }

        wasGrounded = grounded;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.5f,groundLayer);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * 1.1f);
    }
}