using UnityEngine;
using UnityEngine.UI;

public class CombatUI : MonoBehaviour
{
    [Header("UI References")]
    public Text playerHPText;
    public Text enemyHPText;
    public Text combatLogText;
    
    [Header("Combat References")]
    public PlayerCombatant player;
    public EnemyCombatant enemy;
    
    private string combatLog = "";
    
    void Start()
    {
        // Subscribe to combat events
        DamageManager.OnDamageHit += OnDamageHit;
        DamageManager.OnDamageApplied += OnDamageApplied;
        
        UpdateUI();
    }
    
    void Update()
    {
        UpdateUI();
    }
    
    void UpdateUI()
    {
        // Update HP displays
        if (playerHPText != null && player != null)
        {
            playerHPText.text = $"Player HP: {player.CurrentHP:F0}";
        }
        
        if (enemyHPText != null && enemy != null)
        {
            enemyHPText.text = $"Enemy HP: {enemy.CurrentHP:F0}";
        }
        
        // Update combat log
        if (combatLogText != null)
        {
            combatLogText.text = combatLog;
        }
    }
    
    void OnDamageHit(DamageRequest request)
    {
        AddToLog($"{request.source.name} hits {request.target.name}");
    }
    
    void OnDamageApplied(DamageRequest request, float damage)
    {
        AddToLog($"{damage:F1} damage applied to {request.target.name}");
    }
    
    void AddToLog(string message)
    {
        combatLog = $"[{Time.time:F1}] {message}\n" + combatLog;
        if (combatLog.Length > 1000) // Limit log length
        {
            combatLog = combatLog.Substring(0, 1000);
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        DamageManager.OnDamageHit -= OnDamageHit;
        DamageManager.OnDamageApplied -= OnDamageApplied;
    }
}