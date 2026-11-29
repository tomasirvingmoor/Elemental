public class DamageRequest
{
    public Combatant source;
    public Combatant target;
    public DamageData damageData;
    
    public DamageRequest(Combatant source, Combatant target, DamageData damageData)
    {
        this.source = source;
        this.target = target;
        this.damageData = damageData;
    }
}