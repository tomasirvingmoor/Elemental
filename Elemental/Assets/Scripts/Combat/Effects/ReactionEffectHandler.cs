using UnityEngine;

public class ReactionEffectHandler : MonoBehaviour
{
    [Header("Effect Prefabs")]
    public GameObject vaporEffectPrefab;
    public GameObject overloadEffectPrefab;
    public GameObject freezeEffectPrefab;
    public GameObject burningEffectPrefab;
    public GameObject stormEffectPrefab;
    public GameObject electroChargedEffectPrefab;
    public GameObject absorptionEffectPrefab;
    
    [Header("Effect Settings")]
    public float effectDuration = 2.0f;
    public bool destroyEffectOnComplete = true;
    
    private Combatant combatant;
    
    void Start()
    {
        // Get the combatant component
        combatant = GetComponent<Combatant>();
        
        // Note: Since we can't subscribe to onReactionTriggered, we'll trigger effects manually
        // when reactions occur in the combat system
    }
    
    // This method should be called manually when a reaction occurs
    public void TriggerReactionEffect(ReactionType reactionType, Vector3 position)
    {
        // Create visual effect based on reaction type
        CreateReactionEffect(reactionType, position);
    }
    
    void CreateReactionEffect(ReactionType reactionType, Vector3 position)
    {
        GameObject effectPrefab = GetEffectPrefabForReaction(reactionType);
        
        if (effectPrefab != null)
        {
            // Instantiate the effect
            GameObject effectInstance = Instantiate(effectPrefab, position, Quaternion.identity);
            
            // Destroy the effect after duration if set to auto-destroy
            if (destroyEffectOnComplete)
            {
                Destroy(effectInstance, effectDuration);
            }
        }
    }
    
    GameObject GetEffectPrefabForReaction(ReactionType reactionType)
    {
        switch (reactionType)
        {
            case ReactionType.Vapor:
                return vaporEffectPrefab;
            case ReactionType.Overload:
                return overloadEffectPrefab;
            case ReactionType.Freeze:
                return freezeEffectPrefab;
            case ReactionType.Burning:
                return burningEffectPrefab;
            case ReactionType.Storm:
                return stormEffectPrefab;
            case ReactionType.ElectroCharged:
                return electroChargedEffectPrefab;
            case ReactionType.Absorption:
                return absorptionEffectPrefab;
            default:
                return null;
        }
    }
    
    // Public methods for manual effect triggering
    public void TriggerVaporEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Vapor, position);
    }
    
    public void TriggerOverloadEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Overload, position);
    }
    
    public void TriggerFreezeEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Freeze, position);
    }
    
    public void TriggerBurningEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Burning, position);
    }
    
    public void TriggerStormEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Storm, position);
    }
    
    public void TriggerElectroChargedEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.ElectroCharged, position);
    }
    
    public void TriggerAbsorptionEffect(Vector3 position)
    {
        CreateReactionEffect(ReactionType.Absorption, position);
    }
}