using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class BulkSphereCreator : MonoBehaviour
{
    [ContextMenu("Create 20x20 Grid")]
    public void Create20x20Grid()
    {
        // Clear existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
            else
#endif
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
        
        int gridWidth = 20;
        int gridHeight = 20;
        float spacing = 2.0f;
        float sphereScale = 0.8f;
        float yRandomRange = 5.0f; // Y方向のランダム範囲
        
        Vector3 startPos = new Vector3(
            -(gridWidth - 1) * spacing * 0.5f,
            0,
            -(gridHeight - 1) * spacing * 0.5f
        );
        
        Debug.Log($"Creating {gridWidth}x{gridHeight} sphere grid");
        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                // Calculate position with random Y
                float randomY = Random.Range(-yRandomRange, yRandomRange);
                Vector3 position = startPos + new Vector3(x * spacing, randomY, z * spacing);
                
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.transform.position = position + transform.position;
                sphere.transform.localScale = Vector3.one * sphereScale;
                sphere.name = $"Sphere_{x}_{z}";
                sphere.transform.SetParent(transform);
            }
        }
        
        Debug.Log($"Successfully created {gridWidth * gridHeight} spheres");
        
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(this.gameObject);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(this.gameObject.scene);
        }
#endif
    }
}