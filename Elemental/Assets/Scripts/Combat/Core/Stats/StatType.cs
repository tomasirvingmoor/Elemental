public enum StatType
{
    // Base stats
    HP,
    HPPercent,
    ATK,
    ATKPercent,
    DEF,
    DEFPercent,
    EM, // Elemental Mastery
    CritChance,
    CritDamage,

    // Elemental resistances (spec sec. 17). Fractions: 0.1 = 10%.
    // Appended last: existing serialized StatType values must not shift.
    PyroResistance,
    HydroResistance,
    ElectroResistance,
    AnemoResistance,
    VoidResistance
}