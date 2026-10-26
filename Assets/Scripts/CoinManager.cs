using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;
    public TextMeshProUGUI GemText;
    private int TotalGem = 0;
    void Start()
    {
        if (Instance == null)
            {
            Instance = this;
        }
       }
    public void AddCoins(int amount)
    {
        TotalGem = TotalGem + amount;
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (GemText != null) 
        {
            GemText.text = TotalGem.ToString();
        }
    }
    
}
