using UnityEngine;

public class RespawnScript : MonoBehaviour
{

    public Transform respawnPoint;


    private void OnTriggerEnter2D(Collider2D other)
    {
        other.transform.position = respawnPoint.position;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
