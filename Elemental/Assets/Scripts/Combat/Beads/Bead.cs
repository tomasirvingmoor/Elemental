using System.Collections.Generic;

public class Bead
{
    public string setId;
    public List<StatModifier> stats;
    public int lootTier;

    public Bead(string setId, List<StatModifier> stats, int lootTier)
    {
        this.setId = setId;
        this.stats = stats;
        this.lootTier = lootTier;
    }

    public void ApplyTo(Combatant combatant)
    {
        foreach (var stat in stats)
        {
            // Apply stat modifiers to the combatant
            // This is a simplified implementation - in practice you'd want to track
            // which bead applied which modifier for proper removal
        }
    }
}