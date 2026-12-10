using UnityEngine;
using UnityEngine.InputSystem;

// Test scene driver: LMB = Pyro attack (status=true, 100% ATK) on a dumb enemy.
// All results go to the Unity console. No FindObjectOfType (spec sec. 3 principle 10, sec. 50).
public class AuraDamageTestDriver : MonoBehaviour
{
    [SerializeField] private PlayerCombatant player;
    [SerializeField] private EnemyCombatant enemy;

    // Stats are loaded from ScriptableObject profiles (spec sec. 46: config data in
    // SOs; runtime changes go through StatContainer). The test profile keeps crit
    // damage at 100% so a crit (130) stays distinguishable from Vapor (85) in the log.
    [SerializeField] private CombatStatsProfile playerProfile;
    [SerializeField] private CombatStatsProfile enemyProfile;

    // Explicit reaction config (spec sec. 19). Handed to the ReactionSystem singleton
    // at scene start; without it ProcessReaction refuses to invent behavior.
    [SerializeField] private ReactionRuleTable reactionRules;

    private const float TEST_AURA_DURATION = 5.0f;

    private void Start()
    {
        if (player == null || enemy == null)
        {
            Debug.LogError("[AuraTest] player/enemy references are not assigned in the inspector.");
            return;
        }
        if (playerProfile == null || enemyProfile == null)
        {
            Debug.LogError("[AuraTest] stat profiles are not assigned in the inspector.");
            return;
        }
        if (reactionRules == null)
        {
            Debug.LogError("[AuraTest] reaction rules table is not assigned in the inspector.");
            return;
        }
        ReactionSystem.Instance.rules = reactionRules;

        playerProfile.ApplyTo(player.stats);
        enemyProfile.ApplyTo(enemy.stats);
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

        Log("Test scene ready. LMB = Pyro status attack. RMB = Anemo status attack. " +
            "H = seed Hydro aura (5s) on enemy. F = toggle enemy FreezeResistance. R = reset.");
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
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            AttackWithAnemo();
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                SeedHydroAura();
            }
            else if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                ToggleEnemyFreezeResistance();
            }
            else if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ResetTest();
            }
        }
    }

    private void AttackWithPyro()
    {
        // Spec sec. 30: attacking is an action - a frozen attacker cannot start it.
        if (!player.CanPerformAction())
        {
            Log("Attack blocked: player is frozen.");
            return;
        }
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

    private void AttackWithAnemo()
    {
        // Freeze tester (spec sec. 30): Hydro aura on the enemy + Anemo hit = Freeze.
        if (!player.CanPerformAction())
        {
            Log("Attack blocked: player is frozen.");
            return;
        }
        if (player.IsDead || enemy.IsDead)
        {
            Log("Attack ignored: attacker or target is dead.");
            return;
        }

        DamageData data = new DamageData(Element.Anemo, true, DamageSource.Attack);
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

    private void ToggleEnemyFreezeResistance()
    {
        // Spec sec. 30 test path: with the boolean stat on, a Freeze on the enemy keeps
        // aura + visual but stops blocking actions.
        float current = enemy.stats.GetStat(StatType.FreezeResistance);
        enemy.stats.SetBaseStat(StatType.FreezeResistance, current >= 0.5f ? 0f : 1f);
        Log($"Enemy FreezeResistance -> {(enemy.stats.GetStat(StatType.FreezeResistance) >= 0.5f ? "ON" : "OFF")}");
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
