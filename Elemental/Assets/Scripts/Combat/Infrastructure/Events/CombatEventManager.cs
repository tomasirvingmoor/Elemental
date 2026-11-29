using System;
using UnityEngine;

public class CombatEventManager : MonoBehaviour
{
    // Singleton pattern
    private static CombatEventManager instance;
    public static CombatEventManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("CombatEventManager");
                instance = go.AddComponent<CombatEventManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    // Combat Events
    public event Action<Combatant, DamageRequest> OnDamageHit;
    public event Action<Combatant, DamageRequest, float> OnDamageApplied;
    public event Action<Combatant, ReactionResult> OnReactionTriggered;
    public event Action<Combatant> OnCombatantDied;
    public event Action<Combatant, EffectInstance> OnEffectApplied;
    public event Action<Combatant, AuraType> OnAuraChanged;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Event triggering methods
    public void TriggerDamageHit(Combatant target, DamageRequest request)
    {
        OnDamageHit?.Invoke(target, request);
    }

    public void TriggerDamageApplied(Combatant target, DamageRequest request, float damage)
    {
        OnDamageApplied?.Invoke(target, request, damage);
    }

    public void TriggerReaction(Combatant target, ReactionResult reaction)
    {
        OnReactionTriggered?.Invoke(target, reaction);
    }

    public void TriggerCombatantDeath(Combatant combatant)
    {
        OnCombatantDied?.Invoke(combatant);
    }

    public void TriggerEffectApplied(Combatant target, EffectInstance effect)
    {
        OnEffectApplied?.Invoke(target, effect);
    }

    public void TriggerAuraChanged(Combatant target, AuraType auraType)
    {
        OnAuraChanged?.Invoke(target, auraType);
    }

    // Utility method to subscribe to all events at once
    public void SubscribeToAllEvents(
        Action<Combatant, DamageRequest> onDamageHit = null,
        Action<Combatant, DamageRequest, float> onDamageApplied = null,
        Action<Combatant, ReactionResult> onReactionTriggered = null,
        Action<Combatant> onCombatantDied = null,
        Action<Combatant, EffectInstance> onEffectApplied = null,
        Action<Combatant, AuraType> onAuraChanged = null)
    {
        if (onDamageHit != null) OnDamageHit += onDamageHit;
        if (onDamageApplied != null) OnDamageApplied += onDamageApplied;
        if (onReactionTriggered != null) OnReactionTriggered += onReactionTriggered;
        if (onCombatantDied != null) OnCombatantDied += onCombatantDied;
        if (onEffectApplied != null) OnEffectApplied += onEffectApplied;
        if (onAuraChanged != null) OnAuraChanged += onAuraChanged;
    }

    // Utility method to unsubscribe from all events at once
    public void UnsubscribeFromAllEvents(
        Action<Combatant, DamageRequest> onDamageHit = null,
        Action<Combatant, DamageRequest, float> onDamageApplied = null,
        Action<Combatant, ReactionResult> onReactionTriggered = null,
        Action<Combatant> onCombatantDied = null,
        Action<Combatant, EffectInstance> onEffectApplied = null,
        Action<Combatant, AuraType> onAuraChanged = null)
    {
        if (onDamageHit != null) OnDamageHit -= onDamageHit;
        if (onDamageApplied != null) OnDamageApplied -= onDamageApplied;
        if (onReactionTriggered != null) OnReactionTriggered -= onReactionTriggered;
        if (onCombatantDied != null) OnCombatantDied -= onCombatantDied;
        if (onEffectApplied != null) OnEffectApplied -= onEffectApplied;
        if (onAuraChanged != null) OnAuraChanged -= onAuraChanged;
    }
}