using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public float FallGravity = 2f;
    public GameObject FallingS;
    void Start()
    {
       // Rigidbody2D rb = GetComponent<Rigidbody2D>();
      //  rb.gravityScale = FallGravity;
    }

    
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FallingS.GetComponent<Rigidbody2D>().gravityScale = FallGravity;
        }
    }
}
