using System.Collections.Generic;
using UnityEngine;

public class TargetingData
{
    private Combatant owner;
    
    public TargetingData(Combatant combatant)
    {
        owner = combatant;
    }

    public bool IsValidTarget(Combatant target, TargetingRule rule)
    {
        if (target == null) return false;
        if (target == owner) return rule == TargetingRule.Self;
        
        switch (rule)
        {
            case TargetingRule.Self:
                return target == owner;
                
            case TargetingRule.Allies:
                return target.faction == owner.faction;
                
            case TargetingRule.Enemies:
                return IsEnemy(target);
                
            case TargetingRule.Everyone:
                return true;
                
            case TargetingRule.Custom:
                // Custom targeting logic would go here
                return true;
                
            default:
                return false;
        }
    }

    private bool IsEnemy(Combatant target)
    {
        // Player vs Enemy are enemies
        if (owner.faction == CombatFaction.Player && target.faction == CombatFaction.Enemy) return true;
        if (owner.faction == CombatFaction.Enemy && target.faction == CombatFaction.Player) return true;
        
        // Neutral can be enemy to both
        if (owner.faction == CombatFaction.Neutral || target.faction == CombatFaction.Neutral) return true;
        
        return false;
    }
}

public enum TargetingRule
{
    Self,
    Allies,
    Enemies,
    Everyone,
    Custom
}