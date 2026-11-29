using System.Collections.Generic;

public class BurningEffect : EffectInstance
{
    private float tickInterval = 1.0f;
    private float timeSinceLastTick = 0f;
    private float savedEM; // Saved Elemental Mastery of the source at time of application

    public BurningEffect(Combatant source, Combatant target, float duration) 
        : base(source, target, duration)
    {
        // Save the source's EM at time of application
        savedEM = source.stats.GetStat(StatType.EM);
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

    private void Tick()
    {
        // Create periodic burning damage
        DamageData burnDamage = new DamageData(Element.Pyro, true, DamageSource.Effect);
        // Base damage calculation using saved EM
        float baseDamage = 50 + (savedEM * 0.5f); // Placeholder formula
        burnDamage.additionalDamage = baseDamage;
        
        // Create damage request
        DamageRequest request = new DamageRequest(source, target, burnDamage);
        
        // TODO: Send to DamageManager for processing
        // This would normally be handled by a central damage system
    }
}