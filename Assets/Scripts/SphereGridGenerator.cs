using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SphereGridGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 20;
    public int gridHeight = 20;
    public float spacing = 2.0f;
    
    [Header("Sphere Settings")]
    public float sphereScale = 0.8f;
    public Material sphereMaterial;
    
    [Header("Y Position Randomization")]
    public float yRandomRange = 5.0f; // Y方向のランダム範囲（0を中心に±この値）
    
    [Header("Generation")]
    public bool generateOnStart = true;
    public bool persistInEditor = true; // エディターでも保持
    
    void Start()
    {
        if (generateOnStart)
        {
            GenerateSphereGrid();
        }
    }
    
    [ContextMenu("Generate Sphere Grid")]
    public void GenerateSphereGrid()
    {
        // Clear existing spheres
        ClearExistingSpheres();
        
        // Calculate starting position to center the grid
        Vector3 startPos = new Vector3(
            -(gridWidth - 1) * spacing * 0.5f,
            0,
            -(gridHeight - 1) * spacing * 0.5f
        );
        
        Debug.Log($"Generating {gridWidth}x{gridHeight} sphere grid with spacing {spacing}");
        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                // Calculate position with random Y
                float randomY = Random.Range(-yRandomRange, yRandomRange);
                Vector3 position = startPos + new Vector3(x * spacing, randomY, z * spacing);
                
                // Create sphere
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.transform.position = position + transform.position;
                sphere.transform.localScale = Vector3.one * sphereScale;
                sphere.name = $"Sphere_{x}_{z}";
                
                // Set parent to this object for organization
                sphere.transform.SetParent(transform);
                
                // Apply material if provided
                if (sphereMaterial != null)
                {
                    sphere.GetComponent<MeshRenderer>().material = sphereMaterial;
                }
                
                // エディターモードでの保持設定
#if UNITY_EDITOR
                if (persistInEditor && !Application.isPlaying)
                {
                    // シーンに保存されるようにする
                    EditorUtility.SetDirty(sphere);
                    UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sphere.scene);
                }
#endif
            }
        }
        
        Debug.Log($"Successfully generated {gridWidth * gridHeight} spheres");
        
#if UNITY_EDITOR
        if (persistInEditor && !Application.isPlaying)
        {
            EditorUtility.SetDirty(this.gameObject);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(this.gameObject.scene);
        }
#endif
    }
    
    [ContextMenu("Clear Spheres")]
    public void ClearExistingSpheres()
    {
        // Remove all child objects (existing spheres)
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
        
        Debug.Log("Cleared existing spheres");
    }
    
    // エディターでの球生成
#if UNITY_EDITOR
    [ContextMenu("Generate Grid (Editor - Persistent)")]
    public void GeneratePersistentGrid()
    {
        if (!Application.isPlaying)
        {
            persistInEditor = true;
            GenerateSphereGrid();
        }
    }
    
    [ContextMenu("Randomize Y Positions")]
    public void RandomizeYPositions()
    {
        Debug.Log("Randomizing Y positions of existing spheres...");
        
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Sphere_"))
            {
                Vector3 currentPos = child.position;
                float randomY = Random.Range(-yRandomRange, yRandomRange);
                child.position = new Vector3(currentPos.x, transform.position.y + randomY, currentPos.z);
                
#if UNITY_EDITOR
                if (persistInEditor && !Application.isPlaying)
                {
                    EditorUtility.SetDirty(child.gameObject);
                }
#endif
            }
        }
        
        Debug.Log($"Updated Y positions for {transform.childCount} spheres");
        
#if UNITY_EDITOR
        if (persistInEditor && !Application.isPlaying)
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(this.gameObject.scene);
        }
#endif
    }
#endif
}