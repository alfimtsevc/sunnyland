using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    Rigidbody2D rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
