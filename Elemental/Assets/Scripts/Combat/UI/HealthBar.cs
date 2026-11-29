using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    public Slider healthSlider;
    public Text healthText;
    public Image fillImage;
    
    [Header("Colors")]
    public Color highHealthColor = Color.green;
    public Color mediumHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;
    
    private Combatant combatant;
    
    void Start()
    {
        // Find the enemy combatant in the scene
        combatant = FindObjectOfType<EnemyCombatant>();
    }
    
    void Update()
    {
        // Update health bar every frame
        if (combatant != null)
        {
            UpdateHealthBar(combatant.CurrentHP, combatant.MaxHP);
        }
    }
    
    void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        
        if (healthText != null)
        {
            healthText.text = $"{Mathf.RoundToInt(currentHealth)}/{Mathf.RoundToInt(maxHealth)}";
        }
        
        if (fillImage != null)
        {
            float healthPercentage = maxHealth > 0 ? currentHealth / maxHealth : 0;
            
            // Update color based on health percentage
            if (healthPercentage > 0.6f)
            {
                fillImage.color = highHealthColor;
            }
            else if (healthPercentage > 0.3f)
            {
                fillImage.color = mediumHealthColor;
            }
            else
            {
                fillImage.color = lowHealthColor;
            }
        }
    }
}