using System;
using UnityEngine;

public class DamageManager
{
    public static event Action<DamageRequest> OnDamageHit;
    public static event Action<DamageRequest, float> OnDamageApplied;

    // TODO BALANCE: spec sec. 17 requires per-element resistances; values now live
    // in the target's StatContainer (base 10%, seeded from CombatStatsProfile).

    public static void ProcessDamageRequest(DamageRequest request)
    {
        // 3. Confirm DamageHit (fires even if final damage ends up 0, spec sec. 11)
        OnDamageHit?.Invoke(request);
        CombatEventManager.Instance.TriggerDamageHit(request.target, request);

        // 5-7. Read current aura, detect and process reaction.
        // Aura must not change before this request finishes calculating (spec sec. 20).
        ReactionResult reactionResult = null;
        if (request.damageData.status)
        {
            Aura targetAura = request.target.auraController.GetCurrentAura();
            reactionResult = ReactionSystem.Instance.ProcessReaction(
                targetAura, request.damageData.element, request.damageData,
                request.source, request.target);

            if (reactionResult != null && reactionResult.reactionType != ReactionType.None)
            {
                CombatEventManager.Instance.TriggerReaction(request.target, reactionResult);
            }
        }

        // 8-16. Calculate final damage
        float finalDamage = CalculateDamage(request, reactionResult);

        // 17-18. Apply to HP; DamageApplied only if HP actually decreased
        if (finalDamage > 0)
        {
            float removed = request.target.AdjustCurrentHP(-finalDamage);
            if (removed > 0)
            {
                OnDamageApplied?.Invoke(request, removed);
                CombatEventManager.Instance.TriggerDamageApplied(request.target, request, removed);
            }
        }

        // 19. Aura transition / aftermath
        if (reactionResult != null && reactionResult.auraTransition != null)
        {
            var transition = reactionResult.auraTransition;
            if (transition.newAuraType == AuraType.None)
            {
                request.target.auraController.RemoveAura();
            }
            else
            {
                request.target.auraController.ApplyAura(
                    transition.newAuraType,
                    transition.newElement,
                    transition.duration);
            }
            CombatEventManager.Instance.TriggerAuraChanged(request.target, transition.newAuraType);
        }

        // Apply effects produced by the reaction
        if (reactionResult != null)
        {
            foreach (var effect in reactionResult.effectsToApply)
            {
                request.target.effectContainer.AddEffect(effect);
                CombatEventManager.Instance.TriggerEffectApplied(request.target, effect);
            }
        }

        // 20. Additional reaction actions (e.g. Overload explosion)
        if (reactionResult != null)
        {
            foreach (var action in reactionResult.additionalActions)
            {
                action?.Invoke();
            }
        }
    }

    private static float CalculateDamage(DamageRequest request, ReactionResult reactionResult)
    {
        // 9. Scaling (spec sec. 13) + 10. AdditionalDamage (spec sec. 15)
        float baseDamage = request.damageData.additionalDamage;
        foreach (var scaling in request.damageData.scalings)
        {
            baseDamage += request.source.stats.GetStat(scaling.statType) * scaling.multiplier;
        }

        // 11. Damage affixes (additive percent, spec sec. 16)
        float affixMultiplier = 1.0f;
        foreach (var affix in request.damageData.affixes)
        {
            if (affix.AppliesTo(request.damageData))
            {
                affixMultiplier += affix.bonus / 100f;
            }
        }
        float damage = baseDamage * affixMultiplier;

        // 12. Crit (spec sec. 18: CritChance may exceed 100% -> guaranteed crit, no clamp)
        float critChance = request.damageData.critChance;
        float critDamage = request.damageData.critDamage;
        bool isCrit = UnityEngine.Random.value < critChance;

        if (isCrit)
        {
            float critDamageTotal = critDamage;

            // Spec sec. 32: a Storm target takes increased crit damage from any crit hit.
            var stormEffect = request.target.effectContainer.GetEffect<StormDamageEffect>();
            if (stormEffect != null)
            {
                critDamageTotal += stormEffect.GetCritDamageBonus() / 100f;
            }

            damage *= 1.0f + critDamageTotal;
        }

        // 13. Resistance (spec sec. 17: per-element stat read from the target)
        damage *= 1.0f - GetResistanceForElement(request.target.stats, request.damageData.element);

        // 14. Reaction modifiers (multiplicative, spec sec. 14)
        if (reactionResult != null)
        {
            foreach (var modifier in reactionResult.damageModifiers)
            {
                damage *= modifier.multiplier;
            }
        }

        // 15. Flat DEF subtraction (confirmed by user 2026-11-27; replaces invented ratio formula)
        float targetDEF = request.target.stats.GetStat(StatType.DEF);
        damage -= targetDEF;

        // 16. FinalDamage
        return Math.Max(0, damage);
    }

    private static float GetResistanceForElement(StatContainer targetStats, Element element)
    {
        switch (element)
        {
            case Element.Pyro:
                return targetStats.GetStat(StatType.PyroResistance);
            case Element.Hydro:
                return targetStats.GetStat(StatType.HydroResistance);
            case Element.Electro:
                return targetStats.GetStat(StatType.ElectroResistance);
            case Element.Anemo:
                return targetStats.GetStat(StatType.AnemoResistance);
            case Element.Void:
                return targetStats.GetStat(StatType.VoidResistance);
            default:
                return 0f;
        }
    }
}
