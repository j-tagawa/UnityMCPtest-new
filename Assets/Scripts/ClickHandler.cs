using UnityEngine;

public class ClickHandler : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log($"Clicked on {gameObject.name} at position {transform.position}");
    }
    
    void OnMouseEnter()
    {
        // Change color when mouse hovers
        GetComponent<MeshRenderer>().material.color = Color.red;
    }
    
    void OnMouseExit()
    {
        // Reset color when mouse exits
        GetComponent<MeshRenderer>().material.color = Color.white;
    }
}