using UnityEngine;

// One row of the reaction config table (spec sec. 19: explicit rules, never an
// automatic derivation from reactionElement+incomingElement). Data only (sec. 46);
// reaction-specific behavior (effects, explosion actions) is attached by the
// factory switch in ReactionSystem.
[System.Serializable]
public class ReactionRule
{
    [Tooltip("Aura the target must currently have. None = no active aura.")]
    public AuraType requiredAura = AuraType.None;

    [Tooltip("Element of the incoming status hit.")]
    public Element incomingElement;

    [Tooltip("Reaction reported when this row matches. None = plain apply/refresh.")]
    public ReactionType reaction = ReactionType.None;

    [Tooltip("If true, the hit replaces the target's aura with New Aura below. If false, the aura is left untouched.")]
    public bool changesAura;

    public AuraType newAura = AuraType.None;
    public Element newAuraElement;
    [Min(0f)] public float newAuraDuration;

    [Tooltip("Multiplicative damage modifier applied to the incoming hit (sec. 12 step 14). 1 = no modifier.")]
    public float damageMultiplier = 1f;

    [Tooltip("Duration of the periodic effect this reaction attaches (factory switch). 0 = no effect.")]
    public float effectDuration;
}
