using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerTunic))]
[RequireComponent(typeof(PlayerMiracles))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 8f;
    public float gravity = -20f;
    public float airControl = 0.5f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayer;

    [Header("Flight (Tunic Level 7)")]
    public float flightSpeed = 15f;
    public float flightUpForce = 10f;

    [Header("Camera")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;

    // Components
    private CharacterController controller;
    private PlayerCombat combat;
    private PlayerTunic tunic;
    private PlayerMiracles miracles;

    // State
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;
    private float xRotation = 0f;
    private bool isRunning;
    private bool isFlying;
    private bool wasFlying;

    // Input
    private Vector2 moveInput;
    private bool jumpPressed;
    private bool runHeld;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        combat = GetComponent<PlayerCombat>();
        tunic = GetComponent<PlayerTunic>();
        miracles = GetComponent<PlayerMiracles>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleInput();
        HandleCamera();
        CheckGrounded();
        HandleMovement();
        HandleFlight();
    }

    void HandleInput()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        jumpPressed = Input.GetButtonDown("Jump");
        runHeld = Input.GetButton("Run");

        // Flight toggle for level 7
        if (tunic.CurrentLevel >= 7 && Input.GetButton("Jump") && !isGrounded)
        {
            isFlying = true;
        }
        else if (isGrounded)
        {
            isFlying = false;
        }
    }

    void HandleCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void CheckGrounded()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, controller.height / 2 + groundCheckDistance, groundLayer);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void HandleMovement()
    {
        if (isFlying)
        {
            HandleFlightMovement();
            return;
        }

        currentSpeed = runHeld && !combat.IsAttacking ? runSpeed : walkSpeed;
        isRunning = runHeld && moveInput.magnitude > 0.1f && !combat.IsAttacking;

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            Vector3 targetVelocity = moveDirection * currentSpeed;
            
            if (isGrounded)
            {
                velocity.x = Mathf.Lerp(velocity.x, targetVelocity.x, 10f * Time.deltaTime);
                velocity.z = Mathf.Lerp(velocity.z, targetVelocity.z, 10f * Time.deltaTime);
            }
            else
            {
                velocity.x = Mathf.Lerp(velocity.x, targetVelocity.x, 10f * Time.deltaTime * airControl);
                velocity.z = Mathf.Lerp(velocity.z, targetVelocity.z, 10f * Time.deltaTime * airControl);
            }
        }
        else
        {
            if (isGrounded)
            {
                velocity.x = Mathf.Lerp(velocity.x, 0, 15f * Time.deltaTime);
                velocity.z = Mathf.Lerp(velocity.z, 0, 15f * Time.deltaTime);
            }
        }

        // Jump
        if (jumpPressed && isGrounded && !isFlying)
        {
            velocity.y = jumpForce;
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    void HandleFlightMovement()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
        Vector3 flightVelocity = moveDirection * flightSpeed;

        // Vertical movement
        if (Input.GetButton("Jump"))
            flightVelocity.y = flightUpForce;
        else if (Input.GetButton("Crouch"))
            flightVelocity.y = -flightUpForce;
        else
            flightVelocity.y = 0;

        velocity = Vector3.Lerp(velocity, flightVelocity, 10f * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleFlight()
    {
        bool canFly = tunic.CurrentLevel >= 7 && miracles.CurrentEnergy > 0;
        
        if (canFly && Input.GetButton("Jump") && !isGrounded)
        {
            if (!wasFlying)
            {
                isFlying = true;
                velocity.y = 0;
            }
        }
        else if (isGrounded)
        {
            isFlying = false;
        }

        wasFlying = isFlying;

        // Drain energy while flying
        if (isFlying)
        {
            miracles.UseEnergy(5f * Time.deltaTime);
            if (miracles.CurrentEnergy <= 0)
            {
                isFlying = false;
            }
        }
    }

    public bool IsGrounded => isGrounded;
    public bool IsRunning => isRunning;
    public bool IsFlying => isFlying;
    public Vector3 Velocity => velocity;
}