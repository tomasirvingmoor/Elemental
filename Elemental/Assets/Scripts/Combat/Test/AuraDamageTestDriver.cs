using UnityEngine;
using UnityEngine.InputSystem;

// Test scene driver: LMB = Pyro attack (status=true, 100% ATK) on a dumb enemy.
// All results go to the Unity console. No FindObjectOfType (spec sec. 3 principle 10, sec. 50).
public class AuraDamageTestDriver : MonoBehaviour
{
    [SerializeField] private PlayerCombatant player;
    [SerializeField] private EnemyCombatant enemy;

    // User-confirmed test stats (2026-11-29): 1000 HP, 100 ATK, 50 DEF,
    // 5% crit chance, 100% crit damage (fractions 0.05 / 1.0), 0 EM, no extra affixes.
    private const float TEST_HP = 1000f;
    private const float TEST_ATK = 100f;
    private const float TEST_DEF = 50f;
    private const float TEST_CRIT_CHANCE = 0.05f;
    private const float TEST_CRIT_DAMAGE = 1.0f;
    private const float TEST_AURA_DURATION = 5.0f;

    private void Start()
    {
        if (player == null || enemy == null)
        {
            Debug.LogError("[AuraTest] player/enemy references are not assigned in the inspector.");
            return;
        }

        ConfigureCombatant(player);
        ConfigureCombatant(enemy);
        player.ResetHealth();
        enemy.ResetHealth();

        CombatEventManager mgr = CombatEventManager.Instance;
        mgr.SubscribeToAllEvents(
            onDamageHit: HandleDamageHit,
            onDamageApplied: HandleDamageApplied,
            onReactionTriggered: HandleReaction,
            onCombatantDied: HandleDeath,
            onEffectApplied: HandleEffectApplied,
            onAuraChanged: HandleAuraChanged);

        Log("Test scene ready. LMB = Pyro status attack. H = seed Hydro aura (5s) on enemy. R = reset.");
    }

    private void OnDestroy()
    {
        CombatEventManager mgr = CombatEventManager.Instance;
        mgr.UnsubscribeFromAllEvents(
            onDamageHit: HandleDamageHit,
            onDamageApplied: HandleDamageApplied,
            onReactionTriggered: HandleReaction,
            onCombatantDied: HandleDeath,
            onEffectApplied: HandleEffectApplied,
            onAuraChanged: HandleAuraChanged);
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            AttackWithPyro();
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                SeedHydroAura();
            }
            else if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ResetTest();
            }
        }
    }

    private void ConfigureCombatant(Combatant combatant)
    {
        combatant.stats.SetBaseStat(StatType.HP, TEST_HP);
        combatant.stats.SetBaseStat(StatType.ATK, TEST_ATK);
        combatant.stats.SetBaseStat(StatType.DEF, TEST_DEF);
        combatant.stats.SetBaseStat(StatType.CritChance, TEST_CRIT_CHANCE);
        combatant.stats.SetBaseStat(StatType.CritDamage, TEST_CRIT_DAMAGE);
        combatant.stats.SetBaseStat(StatType.EM, 0f);
    }

    private void AttackWithPyro()
    {
        if (player.IsDead || enemy.IsDead)
        {
            Log("Attack ignored: attacker or target is dead.");
            return;
        }

        DamageData data = new DamageData(Element.Pyro, true, DamageSource.Attack);
        data.AddScaling(StatType.ATK, 1.0f);
        data.critChance = player.stats.GetStat(StatType.CritChance);
        data.critDamage = player.stats.GetStat(StatType.CritDamage);

        DamageManager.ProcessDamageRequest(new DamageRequest(player, enemy, data));
    }

    private void SeedHydroAura()
    {
        // Direct aura application (not via damage) to observe reactions and expiry in the console.
        enemy.auraController.ApplyAura(AuraType.Hydro, Element.Hydro, TEST_AURA_DURATION);
        CombatEventManager.Instance.TriggerAuraChanged(enemy, AuraType.Hydro);
    }

    private void ResetTest()
    {
        player.ResetHealth();
        enemy.ResetHealth();
        player.auraController.RemoveAura();
        enemy.auraController.RemoveAura();
        player.effectContainer.ClearAllEffects();
        enemy.effectContainer.ClearAllEffects();
        Log("Reset: HP restored, auras and effects cleared.");
    }

    private void HandleDamageHit(Combatant target, DamageRequest request)
    {
        Log($"DamageHit: {request.source.gameObject.name} -> {target.gameObject.name}, " +
            $"element={request.damageData.element}, status={request.damageData.status}");
    }

    private void HandleDamageApplied(Combatant target, DamageRequest request, float damage)
    {
        Log($"DamageApplied: {damage:0.##} to {target.gameObject.name}, " +
            $"HP {target.CurrentHP:0.##}/{target.MaxHP:0.##}");
    }

    private void HandleReaction(Combatant target, ReactionResult result)
    {
        Log($"ReactionTriggered on {target.gameObject.name}: {result.reactionType}");
    }

    private void HandleEffectApplied(Combatant target, EffectInstance effect)
    {
        Log($"EffectApplied on {target.gameObject.name}: {effect.GetType().Name}");
    }

    private void HandleAuraChanged(Combatant target, AuraType newAura)
    {
        string remaining = newAura != AuraType.None
            ? $", remaining {target.auraController.GetCurrentAura().GetRemainingTime():0.##}s"
            : "";
        Log($"AuraChanged: {target.gameObject.name} -> {newAura}{remaining}");
    }

    private void HandleDeath(Combatant combatant)
    {
        Log($"CombatantDied: {combatant.gameObject.name}");
    }

    private static void Log(string message)
    {
        Debug.Log("[AuraTest] " + message);
    }
}
