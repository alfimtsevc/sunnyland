using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Health PlayerHealth;
    public Image TotalHealthBar;
    public Image CurrentHealthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealthBar.fillAmount = PlayerHealth.CurrentHealth / 5;
    }

    // Update is called once per frame
    void Update()
    {
        CurrentHealthBar.fillAmount = PlayerHealth.CurrentHealth / 5;
    }
}
