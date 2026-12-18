using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 RespawnPoint;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RespawnPoint = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }
    public void Respawn()
    {
        transform.position = RespawnPoint;
        if(rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    public void SetCheckPoint(Vector3 newPosition)
    {
        RespawnPoint = newPosition;
    }
}
