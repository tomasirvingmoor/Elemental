using System.Collections.Generic;
using UnityEngine;

// Ordered config table of explicit ReactionRules (spec sec. 19). First match wins.
// Rows are matched on (target aura type, incoming element) - NOT on
// aura.reactionElement, which is what sec. 19 forbids deriving from.
[CreateAssetMenu(fileName = "ReactionRules", menuName = "Combat/Reaction Rules Table")]
public class ReactionRuleTable : ScriptableObject
{
    public List<ReactionRule> rules = new List<ReactionRule>();

    public ReactionRule Find(AuraType auraType, Element incomingElement)
    {
        for (int i = 0; i < rules.Count; i++)
        {
            if (rules[i].requiredAura == auraType && rules[i].incomingElement == incomingElement)
                return rules[i];
        }
        return null;
    }
}
