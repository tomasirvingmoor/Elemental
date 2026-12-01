using System;
using UnityEngine;

public class AuraController
{
    private Combatant owner;
    private Aura currentAura;
    
    // Events
    public event Action<Element> OnAuraApplied;
    public event Action<Element> OnAuraRemoved;
    
    public AuraController(Combatant owner)
    {
        this.owner = owner;
        this.currentAura = new Aura();
    }
    
    public void ApplyAura(Element element, float duration)
    {
        // Special case for Void - it absorbs other auras
        if (element == Element.Void)
        {
            // Absorb the current aura
            if (currentAura.IsActive())
            {
                Element absorbedElement = currentAura.reactionElement;
                RemoveAura();
                OnAuraRemoved?.Invoke(absorbedElement);
            }
            
            // Apply Void aura
            currentAura = new Aura(AuraType.None, element, duration);
            OnAuraApplied?.Invoke(element);
            return;
        }
        
        // If there's no current aura, just apply the new one
        if (!currentAura.IsActive())
        {
            AuraType auraType = GetAuraTypeFromElement(element);
            currentAura = new Aura(auraType, element, duration);
            OnAuraApplied?.Invoke(element);
            return;
        }
        
        // If the same element is applied, refresh the duration
        if (currentAura.reactionElement == element)
        {
            currentAura.Refresh(duration);
            return;
        }
        
        // Different element - let the reaction system handle it
        // For now, we'll just replace the aura
        AuraType newAuraType = GetAuraTypeFromElement(element);
        currentAura = new Aura(newAuraType, element, duration);
        OnAuraApplied?.Invoke(element);
    }
    
    // Called every frame from Combatant.Update: an expired aura must become None
    // outside of damage processing too (spec sec. 20/21 lifecycle).
    public void Tick()
    {
        if (currentAura.auraType == AuraType.None)
            return;

        if (currentAura.duration > 0f && !currentAura.IsActive())
        {
            Element expiredElement = currentAura.reactionElement;
            currentAura = new Aura();
            Debug.Log($"[Aura] {owner.gameObject.name}: {expiredElement} aura expired");
            OnAuraRemoved?.Invoke(expiredElement);
            CombatEventManager.Instance.TriggerAuraChanged(owner, AuraType.None);
        }
    }

    public void RemoveAura()
    {
        if (currentAura.IsActive())
        {
            Element removedElement = currentAura.reactionElement;
            currentAura = new Aura();
            OnAuraRemoved?.Invoke(removedElement);
        }
    }
    
    public bool HasAura()
    {
        return currentAura.IsActive();
    }
    
    public Aura GetCurrentAura()
    {
        return currentAura;
    }

    public AuraType GetAuraType()
    {
        return currentAura.auraType;
    }

    public void ApplyAura(AuraType auraType, Element element, float duration)
    {
        currentAura = new Aura(auraType, element, duration);
        OnAuraApplied?.Invoke(element);
    }
    
    private AuraType GetAuraTypeFromElement(Element element)
    {
        switch (element)
        {
            case Element.Pyro:
                return AuraType.Pyro;
            case Element.Hydro:
                return AuraType.Hydro;
            case Element.Electro:
                return AuraType.Electro;
            case Element.Anemo:
                // No Anemo aura exists (spec sec. 19). Anemo only creates auras through
                // reactions, so a raw Anemo application leaves the target without an aura.
                return AuraType.None;
            case Element.Void:
                // Void typically absorbs rather than creates an aura
                return AuraType.None;
            default:
                return AuraType.None;
        }
    }
}