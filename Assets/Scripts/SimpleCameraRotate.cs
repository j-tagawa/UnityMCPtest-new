using UnityEngine;

public class SimpleCameraRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 10.0f;
    public Transform target;
    public float distance = 30.0f;
    public float height = 15.0f;
    
    private float currentAngle = 0f;
    
    void Start()
    {
        // Find SphereGridManager if no target is set
        if (target == null)
        {
            GameObject gridManager = GameObject.Find("SphereGridManager");
            if (gridManager != null)
            {
                target = gridManager.transform;
                Debug.Log("SimpleCameraRotate: Found SphereGridManager as target");
            }
            else
            {
                Debug.LogWarning("SimpleCameraRotate: No target found");
            }
        }
        
        Debug.Log("SimpleCameraRotate: Started with speed " + rotationSpeed);
    }
    
    void Update()
    {
        if (target != null)
        {
            // Update angle
            currentAngle += rotationSpeed * Time.deltaTime;
            
            // Calculate new position
            float radians = currentAngle * Mathf.Deg2Rad;
            Vector3 newPosition = target.position + new Vector3(
                Mathf.Sin(radians) * distance,
                height,
                Mathf.Cos(radians) * distance
            );
            
            // Set position and look at target
            transform.position = newPosition;
            transform.LookAt(target.position);
            
            // Debug output every 60 frames
            if (Time.frameCount % 60 == 0)
            {
                Debug.Log($"SimpleCameraRotate: Angle={currentAngle:F1}, Position={newPosition}");
            }
        }
    }
}