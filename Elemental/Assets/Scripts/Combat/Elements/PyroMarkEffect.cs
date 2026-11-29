public class PyroMarkEffect : EffectInstance
{
    private int pyroHits = 0;
    private const int LOW_THRESHOLD = 5;
    private const int MID_THRESHOLD = 9;
    
    public PyroMarkEffect(Combatant source, Combatant target, float duration) 
        : base(source, target, duration)
    {
    }

    public void RegisterPyroHit()
    {
        pyroHits++;
    }

    public override void OnExpire()
    {
        base.OnExpire();
        TriggerMarkExplosion();
    }

    private void TriggerMarkExplosion()
    {
        // Determine damage multiplier based on hits
        float damageMultiplier = 0.7f; // Default for 0-5 hits
        
        if (pyroHits > MID_THRESHOLD)
        {
            damageMultiplier = 1.5f; // 150% ATK for 10+ hits
        }
        else if (pyroHits > LOW_THRESHOLD)
        {
            damageMultiplier = 1.0f; // 100% ATK for 6-9 hits
        }
        
        // Create damage data for the explosion
        DamageData explosionDamage = new DamageData(Element.Hydro, false, DamageSource.Effect);
        explosionDamage.AddScaling(StatType.ATK, damageMultiplier);
        
        // Create damage request
        DamageRequest request = new DamageRequest(source, target, explosionDamage);
        
        // TODO: Send to DamageManager for processing
        // This would normally be handled by a central damage system
    }
}