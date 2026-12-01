// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class CombatExample : MonoBehaviour
{
    public PlayerCombatant player;
    public EnemyCombatant enemy;

    void Start()
    {
        // Setup a basic combat scenario
        SetupCombatScenario();
        
        // Demonstrate various combat actions
        DemonstrateCombatActions();
    }

    void SetupCombatScenario()
    {
        // Setup player with stats
        if (player != null)
        {
            player.stats.SetBaseStat(StatType.HP, 1000);
            player.stats.SetBaseStat(StatType.ATK, 100);
            player.stats.SetBaseStat(StatType.DEF, 50);
            player.stats.SetBaseStat(StatType.EM, 200);
            player.stats.SetBaseStat(StatType.CritChance, 0.25f);
            player.stats.SetBaseStat(StatType.CritDamage, 1.0f);
        }

        // Setup enemy with stats
        if (enemy != null)
        {
            enemy.stats.SetBaseStat(StatType.HP, 800);
            enemy.stats.SetBaseStat(StatType.ATK, 75);
            enemy.stats.SetBaseStat(StatType.DEF, 40);
        }
    }

    void DemonstrateCombatActions()
    {
        Debug.Log("=== Combat System Demonstration ===");

        // Example 1: Basic physical attack
        BasicAttack();

        // Example 2: Elemental attack with status
        ElementalAttack();

        // Example 3: Skill with scaling
        SkillAttack();

        // Example 4: Applying an aura
        ApplyAura();

        // Example 5: Adding an effect
        ApplyEffect();

        Debug.Log("=== End of Demonstration ===");
    }

    void BasicAttack()
    {
        Debug.Log("--- Basic Attack ---");
        
        // Create a basic physical attack
        DamageData attack = new DamageData(Element.Pyro, true, DamageSource.Attack)
            .ScaleWith(StatType.ATK, 1.0f)
            .AddBonus(50f)
            .WithCritChance(0.25f)
            .WithCritDamage(1.0f);

        DamageRequest request = new DamageRequest(player, enemy, attack);
        DamageManager.ProcessDamageRequest(request);
        
        Debug.Log("Player performs a basic Pyro attack on enemy");
    }

    void ElementalAttack()
    {
        Debug.Log("--- Elemental Attack ---");
        
        // Create an elemental attack
        DamageData attack = new DamageData(Element.Electro, true, DamageSource.Attack)
            .ScaleWith(StatType.ATK, 1.2f) // 120% ATK scaling
            .AddBonus(30f)
            .WithCritChance(0.3f)
            .WithCritDamage(1.2f);

        // Add elemental damage bonus
        attack.AddAffix(new DamageAffix(Element.Electro, 15f, "Electro Bonus"));

        DamageRequest request = new DamageRequest(player, enemy, attack);
        DamageManager.ProcessDamageRequest(request);
        
        Debug.Log("Player performs an Electro attack with bonus damage");
    }

    void SkillAttack()
    {
        Debug.Log("--- Skill Attack ---");
        
        // Create a skill attack
        DamageData skill = new DamageData(Element.Hydro, true, DamageSource.Skill)
            .ScaleWith(StatType.ATK, 1.5f) // 150% ATK scaling
            .ScaleWith(StatType.EM, 0.5f)  // 50% EM scaling
            .AddBonus(100f)
            .WithCritChance(0.4f)
            .WithCritDamage(1.5f);

        // Add skill-specific bonuses
        skill.AddAffix(new DamageAffix(Element.Hydro, 25f, "Hydro Skill Bonus"));

        DamageRequest request = new DamageRequest(player, enemy, skill);
        DamageManager.ProcessDamageRequest(request);
        
        Debug.Log("Player uses a Hydro skill attack");
    }

    void ApplyAura()
    {
        Debug.Log("--- Apply Aura ---");
        
        // Apply a Pyro aura to the enemy
        enemy.auraController.ApplyAura(AuraType.Pyro, Element.Pyro, 8.0f);
        
        Debug.Log("Applied Pyro aura to enemy (8 seconds)");
    }

    void ApplyEffect()
    {
        Debug.Log("--- Apply Effect ---");
        
        // Apply a Pyro Mark effect to the enemy
        PyroMarkEffect pyroMark = new PyroMarkEffect(player, enemy, 10.0f);
        enemy.effectContainer.AddEffect(pyroMark);
        
        // Register a few hits to demonstrate the effect
        for (int i = 0; i < 7; i++)
        {
            pyroMark.RegisterPyroHit();
        }
        
        Debug.Log("Applied Pyro Mark effect to enemy (7 hits registered)");
    }
}