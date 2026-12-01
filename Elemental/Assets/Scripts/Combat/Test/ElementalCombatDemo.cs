// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;
using UnityEngine.UI;

public class ElementalCombatDemo : MonoBehaviour
{
    [Header("Combatants")]
    public PlayerCombatant player;
    public EnemyCombatant enemy;

    [Header("UI Elements")]
    public Text playerHPText;
    public Text enemyHPText;
    public Text combatLog;

    [Header("Demo Settings")]
    public float attackCooldown = 1.0f;
    private float lastAttackTime = 0f;

    private string logText = "";

    void Start()
    {
        InitializeDemo();
    }

    void InitializeDemo()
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
        }

        // Setup enemy
        if (enemy != null)
        {
            enemy.faction = CombatFaction.Enemy;
            enemy.stats.SetBaseStat(StatType.HP, 800);
            enemy.stats.SetBaseStat(StatType.ATK, 70);
            enemy.stats.SetBaseStat(StatType.DEF, 40);
        }

        // Subscribe to combat events
        DamageManager.OnDamageHit += OnDamageHit;
        DamageManager.OnDamageApplied += OnDamageApplied;

        UpdateUI();
        LogMessage("Elemental Combat System Demo Started!");
        LogMessage("Press Space to attack, 1-5 to apply elemental auras");
    }

    void Update()
    {
        HandleInput();
        UpdateUI();
    }

    void HandleInput()
    {
        // Auto-attack every cooldown period
        if (Time.time - lastAttackTime > attackCooldown)
        {
            PerformPlayerAttack();
            lastAttackTime = Time.time;
        }

        // Manual element application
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

            LogMessage($"Player attacks with {randomElement} element!");
        }
    }

    void ApplyElementToEnemy(Element element)
    {
        if (enemy != null)
        {
            // Apply aura directly
            AuraType auraType = GetAuraTypeFromElement(element);
            enemy.auraController.ApplyAura(auraType, element, 5.0f);
            LogMessage($"Applied {element} aura to enemy!");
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
                return AuraType.Storm; // Or another appropriate mapping
            case Element.Void:
                return AuraType.None; // Void typically absorbs rather than applies aura
            default:
                return AuraType.None;
        }
    }

    void OnDamageHit(DamageRequest request)
    {
        LogMessage($"{request.source.name} hits {request.target.name}");
    }

    void OnDamageApplied(DamageRequest request, float damage)
    {
        LogMessage($"{damage:F1} damage applied to {request.target.name}");
    }

    void UpdateUI()
    {
        if (playerHPText != null && player != null)
        {
            playerHPText.text = $"Player HP: {player.CurrentHP:F0}";
        }

        if (enemyHPText != null && enemy != null)
        {
            enemyHPText.text = $"Enemy HP: {enemy.CurrentHP:F0}";
        }
    }

    void LogMessage(string message)
    {
        logText = "[" + Time.time.ToString("F1") + "] " + message + "\n" + logText;
        if (logText.Length > 1000) // Limit log length
        {
            logText = logText.Substring(0, 1000);
        }

        if (combatLog != null)
        {
            combatLog.text = logText;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        DamageManager.OnDamageHit -= OnDamageHit;
        DamageManager.OnDamageApplied -= OnDamageApplied;
    }
}