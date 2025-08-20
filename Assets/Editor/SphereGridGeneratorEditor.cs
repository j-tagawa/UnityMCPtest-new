using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SphereGridGenerator))]
public class SphereGridGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        SphereGridGenerator generator = (SphereGridGenerator)target;
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Generate Sphere Grid"))
        {
            generator.GenerateSphereGrid();
        }
        
        if (GUILayout.Button("Clear Spheres"))
        {
            generator.ClearExistingSpheres();
        }
        
        if (GUILayout.Button("Randomize Y Positions"))
        {
            generator.RandomizeYPositions();
        }
        
        GUILayout.Space(5);
        
        if (GUILayout.Button("Stop Play Mode & Generate Grid"))
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
                // Wait for play mode to stop, then generate
                EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            }
            else
            {
                generator.GenerateSphereGrid();
            }
        }
    }
    
    private void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            
            // Find the SphereGridGenerator and generate spheres
            SphereGridGenerator generator = FindObjectOfType<SphereGridGenerator>();
            if (generator != null)
            {
                generator.GenerateSphereGrid();
            }
        }
    }
}