using System.Collections.Generic;
using UnityEngine;

// Spec sec. 28: Overload creates a separate explosion hitbox with its own
// DamageData (DamageSource = Reaction) that goes through DamageManager.
public static class OverloadExplosion
{
    // TODO BALANCE PLACEHOLDER: spec sec. 28 gives "Base Overload Damage = 200 + EM * 1.5"
    // as a design example, not final balance. Radius 1m confirmed by the user (2026-11-27).
    public const float BASE_DAMAGE = 200f;
    public const float EM_MULTIPLIER = 1.5f;
    public const float RADIUS = 1.0f;

    public static void Detonate(Combatant source, Vector3 position)
    {
        if (source == null)
            return;

        float em = source.stats.GetStat(StatType.EM);
        float baseDamage = BASE_DAMAGE + em * EM_MULTIPLIER;

        foreach (Combatant target in FindTargets(position))
        {
            if (target == source || target.IsDead)
                continue;

            DamageData explosionDamage = new DamageData(Element.Pyro, false, DamageSource.Reaction);
            explosionDamage.additionalDamage = baseDamage;

            DamageManager.ProcessDamageRequest(new DamageRequest(source, target, explosionDamage));
        }
    }

    private static List<Combatant> FindTargets(Vector3 position)
    {
        List<Combatant> targets = new List<Combatant>();
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, RADIUS);

        foreach (Collider2D hit in hits)
        {
            Combatant combatant = hit.GetComponent<Combatant>();
            if (combatant != null && !targets.Contains(combatant))
                targets.Add(combatant);
        }

        return targets;
    }
}
