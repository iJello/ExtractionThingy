using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintSpeed = 2f;

    private InputSystem_Actions controls;
    private ResourcePickup currentPickup;

    private Rigidbody rb;
    private bool isGrounded;

    private Vector2 moveInput;
    private Vector3 moveDirection;
    public Transform cam;
    private float currentSpeed;

    private void Awake()
    {
        controls = new InputSystem_Actions();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable() => controls.Player.Enable();
    private void OnDisable() => controls.Player.Disable();

    private void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();
        
        float sprint = controls.Player.Sprint.ReadValue<float>();
        bool interactPressed = controls.Player.Interact.WasPressedThisFrame();
        
        currentSpeed = speed;
        if (sprint > 0.5f)
        {
            currentSpeed = sprintSpeed;
        }
        
        if (interactPressed && currentPickup != null)
        {
            currentPickup.Interact();
            currentPickup = null;
        }
    }

    private void FixedUpdate()
    {
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        
        forward.y = 0f;
        right.y = 0f;
        
        forward.Normalize();
        right.Normalize();
        
        moveDirection = forward * moveInput.y + right * moveInput.x;
        
        Vector3 targetVelocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<ResourcePickup>(out var pickup))
        {
            currentPickup = pickup;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<ResourcePickup>(out var pickup))
        {
            if (currentPickup == pickup)
            {
                currentPickup = null;
            }
        }
    }
}