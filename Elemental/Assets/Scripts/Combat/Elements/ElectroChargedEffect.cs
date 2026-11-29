using System.Collections.Generic;

public class ElectroChargedEffect : EffectInstance
{
    private float tickInterval = 0.5f; // Faster ticking than burning
    private float timeSinceLastTick = 0f;
    private float savedEM; // Saved Elemental Mastery of the source at time of application
    private static List<ElectroChargedEffect> activeCarriers = new List<ElectroChargedEffect>();

    public ElectroChargedEffect(Combatant source, Combatant target, float duration) 
        : base(source, target, duration)
    {
        // Save the source's EM at time of application
        savedEM = source.stats.GetStat(StatType.EM);
        activeCarriers.Add(this);
    }

    public override void OnAttach()
    {
        base.OnAttach();
        // Register with the EC system
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        
        timeSinceLastTick += deltaTime;
        
        if (timeSinceLastTick >= tickInterval)
        {
            Tick();
            timeSinceLastTick -= tickInterval;
        }
    }

    public override void OnExpire()
    {
        base.OnExpire();
        activeCarriers.Remove(this);
    }

    public override void OnDetach()
    {
        base.OnDetach();
        activeCarriers.Remove(this);
    }

    public static int GetActiveCarrierCount()
    {
        return activeCarriers.Count;
    }

    private void Tick()
    {
        // Create periodic electro damage
        DamageData ecDamage = new DamageData(Element.Electro, true, DamageSource.Effect);
        // Base damage calculation using saved EM and number of active carriers
        float baseDamage = 20 + (savedEM * 0.3f) + (GetActiveCarrierCount() * 5f); // Placeholder formula
        ecDamage.additionalDamage = baseDamage;
        
        // EC has specific crit values
        ecDamage.critChance = 0.2f; // 20% crit chance
        ecDamage.critDamage = 1.0f; // 100% crit damage
        
        // Create damage request
        DamageRequest request = new DamageRequest(source, target, ecDamage);
        
        // TODO: Send to DamageManager for processing
        // This would normally be handled by a central damage system
    }
}