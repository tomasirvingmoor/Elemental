using System.Collections.Generic;
using Random = UnityEngine.Random;

public class BeadGenerator
{
    private static readonly StatType[] STAT_TYPES = {
        StatType.ATK, StatType.ATKPercent, StatType.HP, StatType.HPPercent,
        StatType.DEF, StatType.DEFPercent, StatType.EM,
        StatType.CritChance, StatType.CritDamage
    };

    public static Bead GenerateBead(int lootTier, string setId)
    {
        List<StatModifier> stats = new List<StatModifier>();
        
        // Generate 3 random stats
        for (int i = 0; i < 3; i++)
        {
            StatType statType = STAT_TYPES[Random.Range(0, STAT_TYPES.Length)];
            float value = GetStatValueForTier(statType, lootTier);
            stats.Add(new StatModifier(statType, value, "Bead", $"Bead Stat {i+1}"));
        }
        
        return new Bead(setId, stats, lootTier);
    }

    private static float GetStatValueForTier(StatType statType, int lootTier)
    {
        // This is a simplified implementation
        // In a real game, you'd have detailed tables for each stat type and tier
        switch (statType)
        {
            case StatType.ATK:
                return lootTier * 10f;
            case StatType.ATKPercent:
                return lootTier * 2f;
            case StatType.HP:
                return lootTier * 20f;
            case StatType.HPPercent:
                return lootTier * 2f;
            case StatType.DEF:
                return lootTier * 8f;
            case StatType.DEFPercent:
                return lootTier * 2f;
            case StatType.EM:
                return lootTier * 5f;
            case StatType.CritChance:
                return lootTier * 1f;
            case StatType.CritDamage:
                return lootTier * 2f;
            default:
                return 0f;
        }
    }
}