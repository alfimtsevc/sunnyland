using UnityEngine;

public class Bullet : MonoBehaviour
{
    private GameObject Player;
    public float speed;
    private Rigidbody2D rb;
    public int damage = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        if (Player.transform.localScale.x > 0)
        {
            rb.linearVelocity = transform.right * speed;
        }
        else
        {
            rb.linearVelocity = -transform.right * speed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(gameObject, 2f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
}

