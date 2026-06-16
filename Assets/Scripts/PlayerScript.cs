using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public PlayerSettings settings;
    public InputActionAsset InputActions;

    public Transform cam;
    public Transform SpawnPoint;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;


    private Vector2 moveInput;
    private Vector2 lookInput;

    private Rigidbody rb;
    private float rotationX;
    private bool IsGrounded;
    private bool IsWin;

    private Vector3 savedVelocity;
    private bool wasKinematic;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        moveAction = InputActions.FindActionMap("Player").FindAction("Move");
        lookAction = InputActions.FindActionMap("Player").FindAction("Look");
        jumpAction = InputActions.FindActionMap("Player").FindAction("Jump");
        sprintAction = InputActions.FindActionMap("Player").FindAction("Sprint");

    }

    void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (UIMANAGER.inst.Pause)
        {
            if (!rb.isKinematic)
            {
                savedVelocity = rb.linearVelocity;
                wasKinematic = rb.isKinematic;
                rb.isKinematic = true;
            }
            return;
        }
        else if (rb.isKinematic)
        {
            rb.isKinematic = wasKinematic;
            rb.linearVelocity = savedVelocity;
        }

        if (IsWin) return;

        moveInput = moveAction.ReadValue<Vector2>();
        lookInput = lookAction.ReadValue<Vector2>();

        float speed = sprintAction.IsPressed() ? settings.SprintSpeed : settings.WalkSpeed;

        if (jumpAction.WasPressedThisFrame())
        {
            Jump();
        }

        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        rb.MovePosition(transform.position + transform.TransformDirection(move) * speed * Time.deltaTime);

        rotationX += -lookInput.y * settings.RotateSpeed;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        cam.localRotation = Quaternion.Euler(rotationX, 0, 0);

        transform.rotation *= Quaternion.Euler(0, lookInput.x * settings.RotateSpeed, 0);

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UIMANAGER.inst.ShowPauseScreen();
        }
    }

    public void Jump()
    {
        if (IsGrounded)
        {
            rb.AddForce(Vector3.up * settings.JumpSpeed, ForceMode.Impulse);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) IsGrounded = true;

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            transform.position = SpawnPoint.position;
        }

        if (collision.gameObject.CompareTag("End") && !IsWin)
        {
            UIMANAGER.inst.ShowWinScreen();
            IsWin = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) IsGrounded = false;
    }
}
