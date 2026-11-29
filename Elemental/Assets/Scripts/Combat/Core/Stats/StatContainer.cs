using System.Collections.Generic;
using UnityEngine;

public class StatContainer
{
    private Combatant owner;
    private Dictionary<StatType, float> baseStats = new Dictionary<StatType, float>();
    private Dictionary<StatType, List<StatModifier>> flatModifiers = new Dictionary<StatType, List<StatModifier>>();
    private Dictionary<StatType, List<StatModifier>> percentModifiers = new Dictionary<StatType, List<StatModifier>>();

    public StatContainer(Combatant combatant)
    {
        owner = combatant;
        InitializeBaseStats();
    }

    private void InitializeBaseStats()
    {
        // Initialize all stats to 0 by default
        foreach (StatType statType in System.Enum.GetValues(typeof(StatType)))
        {
            baseStats[statType] = 0f;
            flatModifiers[statType] = new List<StatModifier>();
            percentModifiers[statType] = new List<StatModifier>();
        }
    }

    public void SetBaseStat(StatType statType, float value)
    {
        baseStats[statType] = value;
    }

    public float GetBaseStat(StatType statType)
    {
        return baseStats.ContainsKey(statType) ? baseStats[statType] : 0f;
    }

    public void AddFlatModifier(StatType statType, StatModifier modifier)
    {
        if (!flatModifiers.ContainsKey(statType))
            flatModifiers[statType] = new List<StatModifier>();
        
        flatModifiers[statType].Add(modifier);
    }

    public void AddPercentModifier(StatType statType, StatModifier modifier)
    {
        if (!percentModifiers.ContainsKey(statType))
            percentModifiers[statType] = new List<StatModifier>();
        
        percentModifiers[statType].Add(modifier);
    }

    public void RemoveFlatModifier(StatType statType, StatModifier modifier)
    {
        if (flatModifiers.ContainsKey(statType))
            flatModifiers[statType].Remove(modifier);
    }

    public void RemovePercentModifier(StatType statType, StatModifier modifier)
    {
        if (percentModifiers.ContainsKey(statType))
            percentModifiers[statType].Remove(modifier);
    }

    public float GetStat(StatType statType)
    {
        if (!baseStats.ContainsKey(statType))
            return 0f;

        float baseValue = baseStats[statType];
        float flatBonus = 0f;
        float percentBonus = 0f;

        // Calculate flat modifiers
        if (flatModifiers.ContainsKey(statType))
        {
            foreach (var modifier in flatModifiers[statType])
            {
                flatBonus += modifier.value;
            }
        }

        // Calculate percent modifiers
        if (percentModifiers.ContainsKey(statType))
        {
            foreach (var modifier in percentModifiers[statType])
            {
                percentBonus += modifier.value;
            }
        }

        // Formula: FinalStat = BaseStat + Sum(FlatModifiers) + BaseStat * Sum(PercentModifiers)
        return baseValue + flatBonus + (baseValue * percentBonus);
    }
}