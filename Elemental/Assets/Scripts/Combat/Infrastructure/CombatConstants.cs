public static class CombatConstants
{
    // Standard durations for elemental effects
    public const float PYRO_AURA_DURATION = 5.0f;
    public const float HYDRO_AURA_DURATION = 5.0f;
    public const float ELECTRO_AURA_DURATION = 5.0f;
    public const float BURNING_AURA_DURATION = 6.0f;
    public const float FREEZE_AURA_DURATION = 2.5f; // user ruling 2026-12-02 (was 8.0)
    public const float STORM_AURA_DURATION = 7.0f;
    
    // Standard durations for effects
    public const float PYRO_MARK_DURATION = 10.0f;
    public const float ABSORPTION_DURATION = 10.0f;
    public const float ELECTRO_CHARGED_DURATION = 8.0f;
    public const float STORM_EFFECT_DURATION = 7.0f;
    public const float BURNING_EFFECT_DURATION = 6.0f;
    
    // Standard tick rates
    public const float BURNING_TICK_RATE = 1.0f;
    public const float ELECTRO_CHARGED_TICK_RATE = 0.5f;
    
    // Standard crit values for reactions
    public const float ELECTRO_CHARGED_CRIT_CHANCE = 0.2f;
    public const float ELECTRO_CHARGED_CRIT_DAMAGE = 1.0f;
    
    // Resistance caps
    public const float MAX_RESISTANCE = 0.75f; // 75% maximum resistance
    public const float MIN_RESISTANCE = -0.5f; // -50% minimum resistance (vulnerability)
    
    // Defense reduction formulas
    public const float DEFENSE_DIVISOR = 100.0f; // Used in defense reduction calculation
    
    // Crit chance limits
    public const float MAX_CRIT_CHANCE = 1.0f; // 100% maximum crit chance
}