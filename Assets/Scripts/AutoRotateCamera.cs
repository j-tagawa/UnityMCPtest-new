using UnityEngine;

namespace CameraScripts
{
    public class AutoRotateCamera : MonoBehaviour
    {
        [Header("Rotation Settings")]
        public float rotationSpeed = 10.0f; // degrees per second
        public bool rotateAroundY = true;
        public bool rotateAroundX = false;
        public bool rotateAroundZ = false;
        
        [Header("Orbit Settings")]
        public bool orbitAroundTarget = true;
        public Transform orbitTarget;
        public float orbitRadius = 30.0f;
        public float orbitHeight = 15.0f;
        
        private float currentAngle = 0f;
        
        void Start()
        {
            Debug.Log("AutoRotateCamera started - rotating at " + rotationSpeed + " degrees per second");
            
            // If no orbit target specified, try to find SphereGridManager
            if (orbitTarget == null)
            {
                GameObject gridManager = GameObject.Find("SphereGridManager");
                if (gridManager != null)
                {
                    orbitTarget = gridManager.transform;
                    Debug.Log("Found SphereGridManager as orbit target");
                }
            }
        }
        
        void Update()
        {
            if (orbitAroundTarget && orbitTarget != null)
            {
                // Orbit around the target
                currentAngle += rotationSpeed * Time.deltaTime;
                
                // Calculate new position
                float radians = currentAngle * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(
                    Mathf.Sin(radians) * orbitRadius,
                    orbitHeight,
                    Mathf.Cos(radians) * orbitRadius
                );
                
                transform.position = orbitTarget.position + offset;
                
                // Look at the target
                transform.LookAt(orbitTarget.position);
            }
            else
            {
                // Simple rotation in place
                Vector3 rotation = Vector3.zero;
                
                if (rotateAroundY)
                    rotation.y = rotationSpeed * Time.deltaTime;
                if (rotateAroundX)
                    rotation.x = rotationSpeed * Time.deltaTime;
                if (rotateAroundZ)
                    rotation.z = rotationSpeed * Time.deltaTime;
                
                transform.Rotate(rotation);
            }
        }
        
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, Screen.height - 100, 300, 80));
            GUILayout.Label($"Auto Rotate Camera");
            GUILayout.Label($"Speed: {rotationSpeed:F1} deg/sec");
            GUILayout.Label($"Current Angle: {currentAngle:F1}°");
            if (GUILayout.Button("Stop Rotation"))
            {
                enabled = false;
            }
            GUILayout.EndArea();
        }
    }
}