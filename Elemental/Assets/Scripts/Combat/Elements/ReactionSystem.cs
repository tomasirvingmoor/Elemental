using UnityEngine;

// Reaction authority per spec sec. 22. Since the sec. 19 refactor the reaction is
// looked up in an explicit ReactionRuleTable (ScriptableObject config) keyed on
// (current aura AuraType, incoming element) - reactions are never derived from
// aura.reactionElement + incoming element. Type-specific behavior (effects, the
// Overload explosion) is assembled here in a factory switch, because delegates
// and EffectInstances cannot live inside an asset (sec. 46).
public class ReactionSystem
{
    private static ReactionSystem instance;
    public static ReactionSystem Instance
    {
        get
        {
            if (instance == null)
                instance = new ReactionSystem();
            return instance;
        }
    }

    // Config, assigned at bootstrap. No fallback: without a table ProcessReaction
    // cannot invent behavior (sec. 19 "НЕ придумывать автоматически").
    public ReactionRuleTable rules;

    private ReactionSystem()
    {
    }

    public ReactionResult ProcessReaction(Aura currentAura, Element incomingElement, DamageData damageData, Combatant source, Combatant target)
    {
        ReactionResult result = new ReactionResult();

        // Guard 1: only status damage interacts with auras (spec sec. 10).
        if (!damageData.status)
        {
            result.reactionType = ReactionType.None;
            return result;
        }

        if (rules == null)
        {
            Debug.LogError("[ReactionSystem] rules table is not assigned - no reaction processed");
            result.reactionType = ReactionType.None;
            return result;
        }

        bool auraActive = currentAura.IsActive();

        // Guard 2: Void + any active aura = Absorption regardless of aura type
        // (spec sec. 23). Kept before the table: it is element-keyed, not aura-keyed.
        if (incomingElement == Element.Void)
        {
            if (!auraActive)
            {
                // No aura to absorb: no reaction, no aura applied (Void has no AuraType, sec. 19).
                result.reactionType = ReactionType.None;
                return result;
            }
            result.reactionType = ReactionType.Absorption;
            result.auraTransition = new AuraTransition(AuraType.None, Element.Void, 0f);
            result.effectsToApply.Add(new AbsorptionEffect(source, target, 10.0f, currentAura.reactionElement));
            return result;
        }

        // Explicit rule lookup on (aura type, incoming element). An inactive aura
        // matches AuraType.None rows (fresh application, sec. 22/23).
        AuraType auraType = auraActive ? currentAura.auraType : AuraType.None;
        ReactionRule rule = rules.Find(auraType, incomingElement);
        if (rule == null)
        {
            // Undefined combination: report nothing, leave the aura untouched
            // (sec. 25 "НЕ придумывать"). Every documented row exists in the asset.
            result.reactionType = ReactionType.None;
            return result;
        }

        result.reactionType = rule.reaction;

        // Sec. 12 step 14: multiplicative damage modifier from the row (Vapor 1.5x).
        if (rule.damageMultiplier != 1f)
            result.damageModifiers.Add(new DamageModifier(rule.damageMultiplier, rule.reaction.ToString()));

        if (rule.changesAura)
        {
            result.auraTransition = new AuraTransition(rule.newAura, rule.newAuraElement, rule.newAuraDuration);
        }

        // Factory: behavior that cannot live in the asset data.
        switch (rule.reaction)
        {
            case ReactionType.Freeze:
                // Spec sec. 30: the lock lives in this effect (one authority), not in
                // per-system isFrozen checks. Its duration follows the Freeze aura's
                // (rule.newAuraDuration) so aura and lock always expire together.
                result.effectsToApply.Add(new FreezeEffect(source, target, rule.newAuraDuration));
                break;
            case ReactionType.Burning:
                result.effectsToApply.Add(new BurningEffect(source, target, rule.effectDuration));
                break;
            case ReactionType.Storm:
                result.effectsToApply.Add(new StormDamageEffect(source, target, rule.effectDuration));
                break;
            case ReactionType.ElectroCharged:
                result.effectsToApply.Add(new ElectroChargedEffect(source, target, rule.effectDuration));
                break;
            case ReactionType.Overload:
                // Spec sec. 28: separate explosion hitbox, own DamageData through DamageManager.
                result.additionalActions.Add(() => OverloadExplosion.Detonate(source, target.transform.position));
                break;
        }

        return result;
    }
}
