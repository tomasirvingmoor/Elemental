// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class BasicCombatTest : MonoBehaviour
{
    [Header("Combatants")]
    public PlayerCombatant player;
    public EnemyCombatant enemy;
    
    void Start()
    {
        InitializeCombatants();
        Debug.Log("Basic Combat Test Initialized");
        Debug.Log("Press Space to perform attack");
        Debug.Log("Press 1-5 to apply elemental auras");
    }
    
    void Update()
    {
        HandleInput();
    }
    
    void InitializeCombatants()
    {
        // Setup player
        if (player != null)
        {
            player.faction = CombatFaction.Player;
            player.stats.SetBaseStat(StatType.HP, 1000);
            player.stats.SetBaseStat(StatType.ATK, 100);
            player.stats.SetBaseStat(StatType.DEF, 50);
            player.stats.SetBaseStat(StatType.EM, 150);
            player.stats.SetBaseStat(StatType.CritChance, 0.2f);
            player.stats.SetBaseStat(StatType.CritDamage, 0.8f);
            
            // Initialize components if not already done
            if (player.auraController == null)
                player.auraController = new AuraController(player);
                
            if (player.effectContainer == null)
                player.effectContainer = player.gameObject.AddComponent<EffectContainer>();
        }
        
        // Setup enemy
        if (enemy != null)
        {
            enemy.faction = CombatFaction.Enemy;
            enemy.stats.SetBaseStat(StatType.HP, 800);
            enemy.stats.SetBaseStat(StatType.ATK, 70);
            enemy.stats.SetBaseStat(StatType.DEF, 40);
            
            // Initialize components if not already done
            if (enemy.auraController == null)
                enemy.auraController = new AuraController(enemy);
                
            if (enemy.effectContainer == null)
                enemy.effectContainer = enemy.gameObject.AddComponent<EffectContainer>();
        }
    }
    
    void HandleInput()
    {
        // Auto-attack with Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PerformPlayerAttack();
        }
        
        // Apply elemental auras
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Pyro
        {
            ApplyElementToEnemy(Element.Pyro);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) // Hydro
        {
            ApplyElementToEnemy(Element.Hydro);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) // Electro
        {
            ApplyElementToEnemy(Element.Electro);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4)) // Anemo
        {
            ApplyElementToEnemy(Element.Anemo);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5)) // Void
        {
            ApplyElementToEnemy(Element.Void);
        }
    }
    
    void PerformPlayerAttack()
    {
        if (player != null && enemy != null)
        {
            // Create a basic attack with random element
            Element[] elements = { Element.Pyro, Element.Hydro, Element.Electro, Element.Anemo, Element.Void };
            Element randomElement = elements[Random.Range(0, elements.Length)];
            
            DamageData attack = new DamageData(randomElement, true, DamageSource.Attack);
            attack.AddScaling(StatType.ATK, 1.0f);
            attack.additionalDamage = Random.Range(30f, 70f);
            attack.critChance = player.stats.GetStat(StatType.CritChance);
            attack.critDamage = player.stats.GetStat(StatType.CritDamage);
            
            // Add elemental bonus
            float elementalBonus = Random.Range(10f, 30f);
            attack.AddAffix(new DamageAffix(randomElement, elementalBonus));
            
            DamageRequest request = new DamageRequest(player, enemy, attack);
            DamageManager.ProcessDamageRequest(request);
            
            Debug.Log($"Player attacks with {randomElement} element!");
        }
    }
    
    void ApplyElementToEnemy(Element element)
    {
        if (enemy != null)
        {
            // Apply aura directly
            AuraType auraType = GetAuraTypeFromElement(element);
            enemy.auraController.ApplyAura(auraType, element, 5.0f);
            Debug.Log($"Applied {element} aura to enemy!");
        }
    }
    
    AuraType GetAuraTypeFromElement(Element element)
    {
        switch (element)
        {
            case Element.Pyro:
                return AuraType.Pyro;
            case Element.Hydro:
                return AuraType.Hydro;
            case Element.Electro:
                return AuraType.Electro;
            case Element.Anemo:
                return AuraType.Storm;
            case Element.Void:
                return AuraType.None;
            default:
                return AuraType.None;
        }
    }
}