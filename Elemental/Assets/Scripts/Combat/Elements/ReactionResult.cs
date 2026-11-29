using System;
using System.Collections.Generic;

public class ReactionResult
{
    public ReactionType reactionType;
    public AuraTransition auraTransition;
    public List<EffectInstance> effectsToApply;
    public List<DamageModifier> damageModifiers;
    public List<Action> additionalActions;
    public float reactionDamage;
    
    public ReactionResult()
    {
        this.reactionType = ReactionType.None;
        this.auraTransition = null;
        this.effectsToApply = new List<EffectInstance>();
        this.damageModifiers = new List<DamageModifier>();
        this.additionalActions = new List<Action>();
        this.reactionDamage = 0f;
    }
}

public class AuraTransition
{
    public AuraType newAuraType;
    public Element newElement;
    public float duration;
    
    public AuraTransition(AuraType newAuraType, Element newElement, float duration)
    {
        this.newAuraType = newAuraType;
        this.newElement = newElement;
        this.duration = duration;
    }
}

