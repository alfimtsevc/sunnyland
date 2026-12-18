using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private bool IsActivated = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && IsActivated == false)
        {
            IsActivated = true;
            collision.GetComponent<PlayerRespawn>().SetCheckPoint(transform.position);
        }
    }
}
