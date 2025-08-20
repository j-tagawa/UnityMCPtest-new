using UnityEngine;

namespace TestScripts
{
    public class TestSphereGeneration : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("TestSphereGeneration: Starting sphere generation test");
            
            // Find SphereGridGenerator and generate spheres
            SphereGridGenerator generator = FindObjectOfType<SphereGridGenerator>();
            if (generator != null)
            {
                Debug.Log("Found SphereGridGenerator, generating spheres...");
                generator.GenerateSphereGrid();
            }
            else
            {
                Debug.LogError("SphereGridGenerator not found!");
            }
        }
    }
}