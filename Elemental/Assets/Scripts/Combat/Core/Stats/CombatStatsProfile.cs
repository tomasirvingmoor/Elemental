using UnityEngine;

// Static configuration data only (spec sec. 46): SOs hold tuned numbers,
// runtime state stays in StatContainer / AuraController / Combatant.
[CreateAssetMenu(fileName = "NewCombatStatsProfile", menuName = "Combat/Stats Profile")]
public class CombatStatsProfile : ScriptableObject
{
    [Header("Base stats")]
    public float hp = 1000f;
    public float atk = 100f;
    public float def = 50f;
    public float em = 0f;

    [Header("Crit (fractions: 0.05 = 5% chance, 0.5 = +50% crit damage)")]
    public float critChance = 0.05f;
    public float critDamage = 0.5f;

    [Header("Resistances (fractions: 0.1 = 10%, spec sec. 17)")]
    public float pyroResistance = 0.1f;
    public float hydroResistance = 0.1f;
    public float electroResistance = 0.1f;
    public float anemoResistance = 0.1f;
    public float voidResistance = 0.1f;

    public void ApplyTo(StatContainer stats)
    {
        stats.SetBaseStat(StatType.HP, hp);
        stats.SetBaseStat(StatType.ATK, atk);
        stats.SetBaseStat(StatType.DEF, def);
        stats.SetBaseStat(StatType.EM, em);
        stats.SetBaseStat(StatType.CritChance, critChance);
        stats.SetBaseStat(StatType.CritDamage, critDamage);
        stats.SetBaseStat(StatType.PyroResistance, pyroResistance);
        stats.SetBaseStat(StatType.HydroResistance, hydroResistance);
        stats.SetBaseStat(StatType.ElectroResistance, electroResistance);
        stats.SetBaseStat(StatType.AnemoResistance, anemoResistance);
        stats.SetBaseStat(StatType.VoidResistance, voidResistance);
    }
}
