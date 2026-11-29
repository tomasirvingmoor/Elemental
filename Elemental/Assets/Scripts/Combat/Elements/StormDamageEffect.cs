public class StormDamageEffect : EffectInstance
{
    private float critDamageBonus;

    public StormDamageEffect(Combatant source, Combatant target, float duration) 
        : base(source, target, duration)
    {
        // Calculate crit damage bonus based on source's EM at time of application
        float sourceEM = source.stats.GetStat(StatType.EM);
        critDamageBonus = 20 + (sourceEM / 10); // Placeholder formula
    }

    public float GetCritDamageBonus()
    {
        return critDamageBonus;
    }

    // This effect would be applied by the damage system when calculating crit damage
    // if the target has this effect and the incoming damage is a crit
}