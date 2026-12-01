// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;
using UnityEngine.UI;

public class CombatTestManager : MonoBehaviour
{
    [Header("Combat Participants")]
    public PlayerCombatant player;
    public EnemyCombatant enemy;
    
    [Header("UI References")]
    public Text infoText;
    public Text playerStatsText;
    public Text enemyStatsText;
    public Slider enemyHealthSlider;
    
    [Header("Debug Settings")]
    public bool showCombatLog = true;
    public bool autoInitialize = true;
    
    private void Start()
    {
        if (autoInitialize)
        {
            InitializeCombatTest();
        }
    }
    
    private void InitializeCombatTest()
    {
        // Find player and enemy if not set
        if (player == null)
        {
            player = FindObjectOfType<PlayerCombatant>();
        }
        
        if (enemy == null)
        {
            enemy = FindObjectOfType<EnemyCombatant>();
        }
        
        // Setup event listeners
        CombatEventManager.Instance.SubscribeToAllEvents(
            onDamageHit: OnDamageHit,
            onDamageApplied: OnDamageApplied,
            onReactionTriggered: OnReactionTriggered,
            onCombatantDied: OnCombatantDied,
            onEffectApplied: OnEffectApplied,
            onAuraChanged: OnAuraChanged
        );
        
        Debug.Log("Combat Test Manager initialized!");
    }
    
    private void Update()
    {
        // Update UI with current stats
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if (playerStatsText != null && player != null)
        {
            playerStatsText.text = $"Player Stats:\n" +
                                  $"HP: {player.CurrentHP:F0}/{player.MaxHP:F0}\n" +
                                  $"ATK: {player.stats.GetStat(StatType.ATK):F0}\n" +
                                  $"DEF: {player.stats.GetStat(StatType.DEF):F0}\n" +
                                  $"EM: {player.stats.GetStat(StatType.EM):F0}";
        }
        
        if (enemyStatsText != null && enemy != null)
        {
            enemyStatsText.text = $"Enemy Stats:\n" +
                                 $"HP: {enemy.CurrentHP:F0}/{enemy.MaxHP:F0}\n" +
                                 $"ATK: {enemy.stats.GetStat(StatType.ATK):F0}\n" +
                                 $"DEF: {enemy.stats.GetStat(StatType.DEF):F0}";
        }
        
        if (enemyHealthSlider != null && enemy != null)
        {
            float maxHP = enemy.MaxHP;
            float currentHP = enemy.CurrentHP;
            enemyHealthSlider.value = maxHP > 0 ? (currentHP / maxHP) * 100 : 0;
        }
    }
    
    // Event handlers
    private void OnDamageHit(Combatant target, DamageRequest request)
    {
        LogCombatEvent($"Damage Hit: {request.source.gameObject.name} -> {target.gameObject.name} ({request.damageData.element})");
    }
    
    private void OnDamageApplied(Combatant target, DamageRequest request, float damage)
    {
        LogCombatEvent($"Damage Applied: {damage:F0} to {target.gameObject.name}");
    }
    
    private void OnReactionTriggered(Combatant target, ReactionResult reaction)
    {
        if (reaction.reactionType != ReactionType.None)
        {
            LogCombatEvent($"Reaction Triggered: {reaction.reactionType} on {target.gameObject.name}");
        }
    }
    
    private void OnCombatantDied(Combatant combatant)
    {
        LogCombatEvent($"Combatant Died: {combatant.gameObject.name}");
    }
    
    private void OnEffectApplied(Combatant target, EffectInstance effect)
    {
        LogCombatEvent($"Effect Applied: {effect.GetType().Name} to {target.gameObject.name}");
    }
    
    private void OnAuraChanged(Combatant target, AuraType auraType)
    {
        if (auraType != AuraType.None)
        {
            LogCombatEvent($"Aura Changed: {auraType} on {target.gameObject.name}");
        }
    }
    
    private void LogCombatEvent(string message)
    {
        if (showCombatLog)
        {
            Debug.Log($"[Combat Test] {message}");
        }
        
        if (infoText != null)
        {
            infoText.text += $"\n{message}";
            // Keep only the last 10 lines
            string[] lines = infoText.text.Split('\n');
            if (lines.Length > 10)
            {
                infoText.text = string.Join("\n", lines[^10..]);
            }
        }
    }
    
    // Public methods for testing
    public void ResetCombatTest()
    {
        if (player != null)
        {
            player.stats.SetBaseStat(StatType.HP, 1000);
            player.auraController.RemoveAura();
            player.effectContainer.ClearAllEffects();
        }
        
        if (enemy != null)
        {
            enemy.stats.SetBaseStat(StatType.HP, 800);
            enemy.auraController.RemoveAura();
            enemy.effectContainer.ClearAllEffects();
        }
        
        if (infoText != null)
        {
            infoText.text = "Combat Info:\nPress Space to attack\nPress 1-5 for elements\nPress R to reset";
        }
        
        LogCombatEvent("Combat test reset!");
    }
}