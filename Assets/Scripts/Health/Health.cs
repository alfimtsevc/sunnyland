using UnityEngine;

public class Health : MonoBehaviour
{
    public float CurrentHealth;
    public float StartingHealth;
    private bool dead;
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        CurrentHealth = StartingHealth;
    }

    public void TakeDamage(float _damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - _damage, 0, StartingHealth);
        if (CurrentHealth < 0)
        {
            anim.SetTrigger("isDead");
            Destroy(gameObject);
        }
    }
    public void AddHealth(float _add)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + _add, 0, StartingHealth);
    }
        
}
