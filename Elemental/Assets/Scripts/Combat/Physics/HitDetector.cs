using UnityEngine;

public class HitDetector : MonoBehaviour
{
    [Header("Hit Detection Settings")]
    public Combatant source;
    public Element element = Element.Pyro;
    public bool status = true;
    public float baseDamage = 100f;
    public float damageScale = 1.0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detect if we hit a combatant
        Combatant target = other.GetComponent<Combatant>();
        if (target != null && target != source)
        {
            // Create damage data
            DamageData damageData = new DamageData(element, status, DamageSource.Attack);
            damageData.AddScaling(StatType.ATK, damageScale);
            damageData.additionalDamage = baseDamage;

            // Create damage request
            DamageRequest request = new DamageRequest(source, target, damageData);

            // Process the damage
            DamageManager.ProcessDamageRequest(request);
        }
    }

    // Alternative method for manual triggering
    public void TriggerHit(Combatant target)
    {
        if (target != null && target != source)
        {
            // Create damage data
            DamageData damageData = new DamageData(element, status, DamageSource.Attack);
            damageData.AddScaling(StatType.ATK, damageScale);
            damageData.additionalDamage = baseDamage;

            // Create damage request
            DamageRequest request = new DamageRequest(source, target, damageData);

            // Process the damage
            DamageManager.ProcessDamageRequest(request);
        }
    }
}