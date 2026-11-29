using UnityEngine;

public static class CombatExtensions
{
    // Extension methods for Combatant to make the API more fluent
    
    public static float GetHealth(this Combatant combatant)
    {
        return combatant.CurrentHP;
    }
    
    public static float GetMaxHealth(this Combatant combatant)
    {
        return combatant.MaxHP;
    }
    
    public static float GetAttack(this Combatant combatant)
    {
        return combatant.stats.GetStat(StatType.ATK);
    }
    
    public static float GetDefense(this Combatant combatant)
    {
        return combatant.stats.GetStat(StatType.DEF);
    }
    
    public static float GetElementalMastery(this Combatant combatant)
    {
        return combatant.stats.GetStat(StatType.EM);
    }
    
    public static bool IsAlive(this Combatant combatant)
    {
        return combatant.GetHealth() > 0;
    }
    
    public static bool IsDead(this Combatant combatant)
    {
        return combatant.GetHealth() <= 0;
    }
    
    public static void Heal(this Combatant combatant, float amount)
    {
        combatant.AdjustCurrentHP(amount);
    }
    
    public static bool HasAura(this Combatant combatant)
    {
        return combatant.auraController.HasAura();
    }
    
    public static AuraType GetAuraType(this Combatant combatant)
    {
        return combatant.auraController.GetAuraType();
    }
    
    public static bool HasEffect<T>(this Combatant combatant) where T : EffectInstance
    {
        return combatant.effectContainer.HasEffect<T>();
    }
    
    public static T GetEffect<T>(this Combatant combatant) where T : EffectInstance
    {
        return combatant.effectContainer.GetEffect<T>();
    }
    
    public static void AddEffect(this Combatant combatant, EffectInstance effect)
    {
        combatant.effectContainer.AddEffect(effect);
    }
    
    // Extension methods for DamageData to make it easier to work with
    
    public static DamageData WithPyro(this DamageData damageData)
    {
        damageData.element = Element.Pyro;
        return damageData;
    }
    
    public static DamageData WithHydro(this DamageData damageData)
    {
        damageData.element = Element.Hydro;
        return damageData;
    }
    
    public static DamageData WithElectro(this DamageData damageData)
    {
        damageData.element = Element.Electro;
        return damageData;
    }
    
    public static DamageData WithAnemo(this DamageData damageData)
    {
        damageData.element = Element.Anemo;
        return damageData;
    }
    
    public static DamageData WithVoid(this DamageData damageData)
    {
        damageData.element = Element.Void;
        return damageData;
    }
    
    public static DamageData AsStatus(this DamageData damageData, bool status = true)
    {
        damageData.status = status;
        return damageData;
    }
    
    public static DamageData FromAttack(this DamageData damageData)
    {
        damageData.source = DamageSource.Attack;
        return damageData;
    }
    
    public static DamageData FromSkill(this DamageData damageData)
    {
        damageData.source = DamageSource.Skill;
        return damageData;
    }
    
    public static DamageData ScaleWith(this DamageData damageData, StatType stat, float multiplier)
    {
        damageData.AddScaling(stat, multiplier);
        return damageData;
    }
    
    public static DamageData AddBonus(this DamageData damageData, float additionalDamage)
    {
        damageData.additionalDamage += additionalDamage;
        return damageData;
    }
    
    public static DamageData WithCritChance(this DamageData damageData, float critChance)
    {
        damageData.critChance = critChance;
        return damageData;
    }
    
    public static DamageData WithCritDamage(this DamageData damageData, float critDamage)
    {
        damageData.critDamage = critDamage;
        return damageData;
    }
}