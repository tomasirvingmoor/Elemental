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
    VoidResistance,

    // Special Freeze resistance (spec sec. 30). Boolean-like: 1 = immune to the
    // Freeze action lock (the aura and the visual still apply). Appended last:
    // existing serialized StatType values must not shift.
    FreezeResistance
}