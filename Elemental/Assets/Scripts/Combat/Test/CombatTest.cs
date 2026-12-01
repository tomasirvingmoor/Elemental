// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class CombatTest : MonoBehaviour
{
    public Combatant player;
    public Combatant enemy;

    void Start()
    {
        // Subscribe to events
        DamageManager.OnDamageHit += OnDamageHit;
        DamageManager.OnDamageApplied += OnDamageApplied;
        
        // Setup basic stats for player
        if (player != null)
        {
            player.stats.SetBaseStat(StatType.HP, 1000);
            player.stats.SetBaseStat(StatType.ATK, 100);
            player.stats.SetBaseStat(StatType.DEF, 50);
            player.stats.SetBaseStat(StatType.EM, 100);
        }
        
        // Setup basic stats for enemy
        if (enemy != null)
        {
            enemy.stats.SetBaseStat(StatType.HP, 500);
            enemy.stats.SetBaseStat(StatType.ATK, 50);
            enemy.stats.SetBaseStat(StatType.DEF, 30);
        }
    }

    void Update()
    {
        // Press Space to trigger a test attack
        if (Input.GetKeyDown(KeyCode.Space) && player != null && enemy != null)
        {
            TestAttack();
        }
    }

    void TestAttack()
    {
        // Create a basic pyro attack
        DamageData attack = new DamageData(Element.Pyro, true, DamageSource.Attack);
        attack.AddScaling(StatType.ATK, 1.0f);
        attack.additionalDamage = 50f;
        attack.critChance = 0.2f;
        attack.critDamage = 0.5f;

        // Apply a damage affix
        attack.AddAffix(new DamageAffix(Element.Pyro, 20f, "Pyro Bonus"));

        // Create damage request
        DamageRequest request = new DamageRequest(player, enemy, attack);

        // Process the damage
        DamageManager.ProcessDamageRequest(request);
    }

    void OnDamageHit(DamageRequest request)
    {
        Debug.Log($"Damage hit: {request.source.name} -> {request.target.name} ({request.damageData.element})");
    }

    void OnDamageApplied(DamageRequest request, float damage)
    {
        Debug.Log($"Damage applied: {request.source.name} -> {request.target.name} dealt {damage} damage");
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        DamageManager.OnDamageHit -= OnDamageHit;
        DamageManager.OnDamageApplied -= OnDamageApplied;
    }
}