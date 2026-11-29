using System.Collections.Generic;
using UnityEngine;

public class DamageData
{
    public Element element;
    public bool status; // Whether this damage interacts with aura system
    public DamageSource source;
    public List<Scaling> scalings = new List<Scaling>();
    public float additionalDamage = 0f;
    public float critChance = 0f;
    public float critDamage = 0f;
    public List<DamageAffix> affixes = new List<DamageAffix>();
    public List<ReactionModifier> reactionModifiers = new List<ReactionModifier>();
    
    // Additional context if needed
    public Dictionary<string, object> context = new Dictionary<string, object>();

    public DamageData(Element element, bool status, DamageSource source)
    {
        this.element = element;
        this.status = status;
        this.source = source;
    }

    public void AddScaling(StatType statType, float multiplier)
    {
        scalings.Add(new Scaling(statType, multiplier));
    }

    public void AddAffix(DamageAffix affix)
    {
        affixes.Add(affix);
    }

    public void AddReactionModifier(ReactionModifier modifier)
    {
        reactionModifiers.Add(modifier);
    }
}

public struct Scaling
{
    public StatType statType;
    public float multiplier;

    public Scaling(StatType statType, float multiplier)
    {
        this.statType = statType;
        this.multiplier = multiplier;
    }
}

public enum DamageSource
{
    Attack,
    Skill,
    Reaction,
    Effect,
    Environment
}