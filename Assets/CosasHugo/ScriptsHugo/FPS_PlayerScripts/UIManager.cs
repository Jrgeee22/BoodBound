using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText;
    
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Slider healthBar;
    
    [SerializeField] private TextMeshProUGUI scoreText;
    private int scoreCount = 0;
    
    [SerializeField] private TextMeshProUGUI ammoText;
    
    [SerializeField] private Slider staminaBar;

    private void Start()
    {
        UpdateHealth();
        UpdateScore();
    }
    
    public void UpdateHealth()
    {
        healthText.text = "" + playerHealth.currentHealth;
        
        healthBar.value = (float)playerHealth.currentHealth / playerHealth.maxHealth;
    }
    
    
    public void UpdateScore()
    {
        scoreText.text = "Score: " + scoreCount;
    }
    
    public void AddScore(int points)
    {
        scoreCount += points;

        UpdateScore();
    }
    
    public void UpdateAmmo(int currentAmmo, int reserveAmmo)
    {
        ammoText.text = currentAmmo + " / " + reserveAmmo;
    }
    
    public void UpdateStamina(float currentStamina, float maxStamina)
    {
        staminaBar.value = currentStamina / maxStamina;
    }
}
