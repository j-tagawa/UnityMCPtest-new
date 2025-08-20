using UnityEngine;

public class TestMCPScript : MonoBehaviour
{
    public float speed = 5.0f;
    public int health = 100;
    public string playerName = "TestPlayer";
    
    void Start()
    {
        Debug.Log($"TestMCPScript initialized for {playerName}");
        Debug.Log($"Starting speed: {speed}, health: {health}");
    }
    
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);
        }
    }
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log($"{playerName} took {damage} damage. Health: {health}");
        if (health <= 0)
        {
            Debug.LogWarning($"{playerName} has been defeated!");
        }
    }
}