using System.Collections.Generic;
using UnityEngine;

public class BeadLoadout
{
    private Bead[] beads = new Bead[8]; // 8 slots for beads
    private Combatant owner;

    public BeadLoadout(Combatant combatant)
    {
        owner = combatant;
    }

    public bool EquipBead(Bead bead, int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= beads.Length)
            return false;

        // Unequip current bead if exists
        if (beads[slotIndex] != null)
        {
            UnequipBead(slotIndex);
        }

        beads[slotIndex] = bead;
        ApplyBeadStats(bead);
        UpdateSetBonuses();
        return true;
    }

    public bool UnequipBead(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= beads.Length || beads[slotIndex] == null)
            return false;

        RemoveBeadStats(beads[slotIndex]);
        beads[slotIndex] = null;
        UpdateSetBonuses();
        return true;
    }

    private void ApplyBeadStats(Bead bead)
    {
        foreach (var stat in bead.stats)
        {
            // Apply stat to owner
            owner.stats.AddFlatModifier(stat.statType, stat);
        }
    }

    private void RemoveBeadStats(Bead bead)
    {
        foreach (var stat in bead.stats)
        {
            // Remove stat from owner
            owner.stats.RemoveFlatModifier(stat.statType, stat);
        }
    }

    private void UpdateSetBonuses()
    {
        // Count beads per set
        Dictionary<string, int> setCounts = new Dictionary<string, int>();
        foreach (var bead in beads)
        {
            if (bead != null)
            {
                if (setCounts.ContainsKey(bead.setId))
                    setCounts[bead.setId]++;
                else
                    setCounts[bead.setId] = 1;
            }
        }

        // Apply set bonuses
        foreach (var setEntry in setCounts)
        {
            string setId = setEntry.Key;
            int count = setEntry.Value;
            
            // Apply bonuses based on count (2, 4, 6, 8 piece sets)
            ApplySetBonus(setId, count);
        }
    }

    private void ApplySetBonus(string setId, int count)
    {
        // This would apply set bonuses based on the setId and count
        // For example, 2-piece bonus, 4-piece bonus, etc.
        // The actual bonuses would come from configuration data
    }
}