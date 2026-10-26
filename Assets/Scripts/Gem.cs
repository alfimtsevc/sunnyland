using UnityEngine;

public class Gem : MonoBehaviour
{
    private int gemValue = 1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (CoinManager.Instance != null) 
            {
                CoinManager.Instance.AddCoins(gemValue);
            }
            Destroy(gameObject);
        }
    }
}
