using UnityEngine;

public class EnemyCombatant : Combatant
{
    protected override void InitializeComponents()
    {
        // Initialize base components
        base.InitializeComponents();
        
        // Set faction
        faction = CombatFaction.Enemy;
        
        // Enemy-specific initialization can go here
        Debug.Log("Enemy combatant initialized");
    }
    
    public override void TakeDamage(DamageRequest request)
    {
        // Enemy-specific damage handling can go here
        base.TakeDamage(request);
    }
    
    public override void Die()
    {
        base.Die();
        // Enemy-specific death handling
        Debug.Log("Enemy has died!");
        // In a real game, this might trigger loot drops or quest progression
    }
}