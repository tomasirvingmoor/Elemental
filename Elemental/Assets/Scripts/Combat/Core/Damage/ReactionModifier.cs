using UnityEngine;

public class ReactionModifier
{
    public ReactionType reactionType;
    public float multiplier;
    public string description;

    public ReactionModifier(ReactionType reactionType, float multiplier, string description = "")
    {
        this.reactionType = reactionType;
        this.multiplier = multiplier;
        this.description = description;
    }

    public bool AppliesTo(ReactionType type)
    {
        return reactionType == type;
    }
}
