using UnityEngine;

namespace CubeGrid
{
    public class CubeGridGenerator : MonoBehaviour
    {
        public int gridSize = 10;
        public float spacing = 1.5f;
        
        void Start()
        {
            // Only generate if there are no existing grid cubes
            if (GameObject.Find("GridCube_0_0") == null)
            {
                GenerateGrid();
            }
        }
        
        public void GenerateGrid()
        {
            // Clear existing grid cubes
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            for (int i = 0; i < allObjects.Length; i++)
            {
                if (allObjects[i].name.StartsWith("GridCube_"))
                {
                    DestroyImmediate(allObjects[i]);
                }
            }
            
            // Generate 10x10 grid
            for (int x = 0; x < gridSize; x++)
            {
                for (int z = 0; z < gridSize; z++)
                {
                    Vector3 position = new Vector3(x * spacing, 0, z * spacing);
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"GridCube_{x}_{z}";
                    cube.transform.position = position;
                    
                    // Add DontDestroyOnLoad to keep cubes during scene changes
                    DontDestroyOnLoad(cube);
                }
            }
            
            Debug.Log($"Generated {gridSize * gridSize} cubes in a {gridSize}x{gridSize} grid with {spacing} spacing");
        }
        
        [ContextMenu("Regenerate Grid")]
        public void RegenerateGrid()
        {
            GenerateGrid();
        }
    }
}