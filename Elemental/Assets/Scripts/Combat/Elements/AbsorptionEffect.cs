public class AbsorptionEffect : EffectInstance
{
    private Element absorbedElement;
    private float damageBonus;

    public AbsorptionEffect(Combatant source, Combatant target, float duration, Element absorbedElement) 
        : base(source, target, duration)
    {
        this.absorbedElement = absorbedElement;
        // Calculate damage bonus based on source's EM at time of application
        float sourceEM = source.stats.GetStat(StatType.EM);
        damageBonus = 10 + (sourceEM * 0.2f); // Placeholder formula
    }

    public Element GetAbsorbedElement()
    {
        return absorbedElement;
    }

    public float GetDamageBonus()
    {
        return damageBonus;
    }

    // This effect would be applied by the damage system when calculating damage
    // if the incoming damage matches the absorbed element
}