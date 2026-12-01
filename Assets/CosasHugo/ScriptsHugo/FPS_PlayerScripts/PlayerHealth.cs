using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public  int maxHealth = 100;
    public int currentHealth;
    
    public UIManager uiManager;
    
    [SerializeField] private float shieldDuration = 5f;

    private float shieldTimer;
    private bool shieldActive;

    private void Awake()
    {
        currentHealth = maxHealth;
    }
    
    private void Update()
    {
        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;

            if (shieldTimer <= 0)
            {
                shieldActive = false;
            }
        }
    }

    public void ReceiveDamage(int DamageAmount)
    {
        if (shieldActive)
        {
            return;
        }
        
        currentHealth -= DamageAmount;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        
        uiManager.UpdateHealth();
    }

    public void Heal(int HealthAmount)
    {
        currentHealth += HealthAmount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        
        uiManager.UpdateHealth();
    }

    private void Die()
    {
        Debug.Log("Player died");
    }
    
    public void ActivateShield()
    {
        shieldActive = true;
        shieldTimer = shieldDuration;
    }
}
