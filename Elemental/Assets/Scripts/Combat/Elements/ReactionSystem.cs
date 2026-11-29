using System.Collections.Generic;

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

    private Dictionary<Element, Dictionary<Element, ReactionType>> reactionMap;

    private ReactionSystem()
    {
        InitializeReactionMap();
    }

    private void InitializeReactionMap()
    {
        reactionMap = new Dictionary<Element, Dictionary<Element, ReactionType>>
        {
            { Element.Pyro, new Dictionary<Element, ReactionType>
                {
                    { Element.Hydro, ReactionType.Vapor },
                    { Element.Electro, ReactionType.Overload },
                    { Element.Anemo, ReactionType.Burning }
                }
            },
            { Element.Hydro, new Dictionary<Element, ReactionType>
                {
                    { Element.Pyro, ReactionType.Vapor },
                    { Element.Anemo, ReactionType.Freeze },
                    { Element.Electro, ReactionType.ElectroCharged }
                }
            },
            { Element.Electro, new Dictionary<Element, ReactionType>
                {
                    { Element.Pyro, ReactionType.Overload },
                    { Element.Hydro, ReactionType.ElectroCharged },
                    { Element.Anemo, ReactionType.Storm }
                }
            },
            { Element.Anemo, new Dictionary<Element, ReactionType>
                {
                    { Element.Pyro, ReactionType.Burning },
                    { Element.Hydro, ReactionType.Freeze },
                    { Element.Electro, ReactionType.Storm }
                }
            },
            { Element.Void, new Dictionary<Element, ReactionType>
                {
                    { Element.Anemo, ReactionType.Absorption }
                }
            }
        };
    }
    
    private AuraType GetAuraTypeFromElement(Element element)
    {
        switch (element)
        {
            case Element.Pyro:
                return AuraType.Pyro;
            case Element.Hydro:
                return AuraType.Hydro;
            case Element.Electro:
                return AuraType.Electro;
            case Element.Anemo:
                // Anemo can create different auras depending on reaction
                // For direct application, we'll use a default
                return AuraType.Storm;
            case Element.Void:
                // Void typically absorbs rather than creates an aura
                return AuraType.None;
            default:
                return AuraType.None;
        }
    }

    public ReactionResult ProcessReaction(Aura currentAura, Element incomingElement, DamageData damageData, Combatant source, Combatant target)
    {
        ReactionResult result = new ReactionResult();
        
        // Check if incoming damage has status
        if (!damageData.status)
        {
            result.reactionType = ReactionType.None;
            return result;
        }
        
        // Check if target has a usable aura (expired auras count as none)
        if (!currentAura.IsActive())
        {
            // No existing aura, just apply the incoming element as aura if it's status
            result.reactionType = ReactionType.None;
            AuraType auraType = GetAuraTypeFromElement(incomingElement);
            result.auraTransition = new AuraTransition(auraType, incomingElement, 5.0f); // Default duration
            return result;
        }
        
        // Check for Void absorption
        if (incomingElement == Element.Void)
        {
            result.reactionType = ReactionType.Absorption;
            result.auraTransition = new AuraTransition(AuraType.None, Element.Void, 0f);
            result.effectsToApply.Add(new AbsorptionEffect(source, target, 10.0f, currentAura.reactionElement));
            return result;
        }
        
        // Same-element status hit: no reaction, but the new application replaces
        // the remaining duration (spec sec. 21). Keep the existing aura type:
        // e.g. Hydro incoming onto a Freeze aura must stay Freeze, not downgrade to Hydro.
        if (currentAura.reactionElement == incomingElement)
        {
            result.reactionType = ReactionType.None;
            result.auraTransition = new AuraTransition(currentAura.auraType, incomingElement, 5.0f);
            return result;
        }

        // Check for specific reactions
        if (reactionMap.ContainsKey(currentAura.reactionElement) &&
            reactionMap[currentAura.reactionElement].ContainsKey(incomingElement))
        {
            ReactionType reactionType = reactionMap[currentAura.reactionElement][incomingElement];
            result.reactionType = reactionType;
            
            switch (reactionType)
            {
                case ReactionType.Vapor:
                    result.auraTransition = new AuraTransition(AuraType.None, Element.Hydro, 0f);
                    // Vapor boosts the incoming damage
                    result.damageModifiers.Add(new DamageModifier(1.5f, "Vapor")); // TODO BALANCE PLACEHOLDER
                    break;
                    
                case ReactionType.Overload:
                    result.auraTransition = new AuraTransition(AuraType.None, Element.Pyro, 0f);
                    // Spec sec. 28: separate explosion hitbox, own DamageData through DamageManager
                    result.additionalActions.Add(() => OverloadExplosion.Detonate(source, target.transform.position));
                    break;
                    
                case ReactionType.Freeze:
                    result.auraTransition = new AuraTransition(AuraType.Freeze, Element.Hydro, 8.0f);
                    break;
                    
                case ReactionType.Burning:
                    result.auraTransition = new AuraTransition(AuraType.Burning, Element.Pyro, 6.0f);
                    // Start periodic burning damage
                    result.effectsToApply.Add(new BurningEffect(source, target, 6.0f));
                    break;
                    
                case ReactionType.Storm:
                    result.auraTransition = new AuraTransition(AuraType.Storm, Element.Electro, 7.0f);
                    // Apply storm damage effect
                    result.effectsToApply.Add(new StormDamageEffect(source, target, 7.0f));
                    break;
                    
                case ReactionType.ElectroCharged:
                    result.auraTransition = new AuraTransition(AuraType.None, Element.Electro, 0f);
                    // Apply electrocharged effect
                    result.effectsToApply.Add(new ElectroChargedEffect(source, target, 8.0f));
                    break;
            }
        }
        
        return result;
    }
}