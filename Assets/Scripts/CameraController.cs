using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Movement")]
    public float moveSpeed = 10.0f;
    public float fastMoveSpeed = 20.0f;
    public float mouseSensitivity = 2.0f;
    public float upDownRange = 60.0f;
    
    [Header("Controls")]
    public KeyCode fastMoveKey = KeyCode.LeftShift;
    
    private float verticalRotation = 0;
    private bool isMouseLocked = false;
    
    void Start()
    {
        // Set initial rotation
        verticalRotation = transform.eulerAngles.x;
        
        Debug.Log("Camera Controller initialized. Controls:");
        Debug.Log("- WASD: Move camera");
        Debug.Log("- QE: Move up/down");
        Debug.Log("- Mouse: Look around (right-click to enable)");
        Debug.Log("- Shift: Fast movement");
        Debug.Log("- ESC: Unlock mouse");
    }
    
    void Update()
    {
        // Mouse look control
        HandleMouseLook();
        
        // Movement
        HandleMovement();
        
        // Mouse lock/unlock
        HandleMouseLock();
    }
    
    void HandleMouseLook()
    {
        if (isMouseLocked || Input.GetMouseButton(1)) // Right mouse button held
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            
            // Horizontal rotation (Y-axis)
            transform.Rotate(0, mouseX, 0);
            
            // Vertical rotation (X-axis) with limits
            verticalRotation -= mouseY;
            verticalRotation = Mathf.Clamp(verticalRotation, -upDownRange, upDownRange);
            transform.localEulerAngles = new Vector3(verticalRotation, transform.localEulerAngles.y, 0);
        }
    }
    
    void HandleMovement()
    {
        float currentMoveSpeed = Input.GetKey(fastMoveKey) ? fastMoveSpeed : moveSpeed;
        
        Vector3 moveDirection = Vector3.zero;
        
        // Forward/Backward
        if (Input.GetKey(KeyCode.W))
            moveDirection += transform.forward;
        if (Input.GetKey(KeyCode.S))
            moveDirection -= transform.forward;
        
        // Left/Right
        if (Input.GetKey(KeyCode.A))
            moveDirection -= transform.right;
        if (Input.GetKey(KeyCode.D))
            moveDirection += transform.right;
        
        // Up/Down
        if (Input.GetKey(KeyCode.Q))
            moveDirection -= transform.up;
        if (Input.GetKey(KeyCode.E))
            moveDirection += transform.up;
        
        // Apply movement
        if (moveDirection != Vector3.zero)
        {
            moveDirection.Normalize();
            transform.position += moveDirection * currentMoveSpeed * Time.deltaTime;
        }
    }
    
    void HandleMouseLock()
    {
        // Toggle mouse lock with middle mouse button
        if (Input.GetMouseButtonDown(2))
        {
            isMouseLocked = !isMouseLocked;
            Cursor.lockState = isMouseLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isMouseLocked;
        }
        
        // Unlock mouse with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isMouseLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        // Lock mouse with right click (temporary)
        if (Input.GetMouseButtonDown(1))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
        if (Input.GetMouseButtonUp(1) && !isMouseLocked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    
    void OnGUI()
    {
        if (!isMouseLocked)
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label("Camera Controls:");
            GUILayout.Label("WASD - Move");
            GUILayout.Label("QE - Up/Down");
            GUILayout.Label("Right Click - Look around");
            GUILayout.Label("Middle Click - Lock/Unlock mouse");
            GUILayout.Label("Shift - Fast move");
            GUILayout.Label("ESC - Unlock mouse");
            GUILayout.EndArea();
        }
    }
}