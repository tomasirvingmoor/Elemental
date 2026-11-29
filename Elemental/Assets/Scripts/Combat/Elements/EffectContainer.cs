using System.Collections.Generic;
using UnityEngine;

public class EffectContainer : MonoBehaviour
{
    private List<EffectInstance> effects = new List<EffectInstance>();
    private Combatant owner;

    private void Awake()
    {
        owner = GetComponent<Combatant>();
    }

    private void Update()
    {
        // Update all effects
        for (int i = effects.Count - 1; i >= 0; i--)
        {
            var effect = effects[i];
            effect.OnUpdate(Time.deltaTime);
            
            if (effect.IsExpired())
            {
                effect.OnExpire();
                effect.OnDetach();
                effects.RemoveAt(i);
            }
        }
    }

    public void AddEffect(EffectInstance effect)
    {
        // Check if effect already exists and should be refreshed instead
        foreach (var existingEffect in effects)
        {
            if (existingEffect.GetType() == effect.GetType())
            {
                // Refresh existing effect instead of adding duplicate
                existingEffect.Refresh(effect);
                return;
            }
        }
        
        effects.Add(effect);
        effect.OnAttach();
    }

    public void RemoveEffect(EffectInstance effect)
    {
        if (effects.Contains(effect))
        {
            effect.OnExpire();
            effect.OnDetach();
            effects.Remove(effect);
        }
    }

    public bool HasEffect<T>() where T : EffectInstance
    {
        foreach (var effect in effects)
        {
            if (effect is T)
                return true;
        }
        return false;
    }

    public T GetEffect<T>() where T : EffectInstance
    {
        foreach (var effect in effects)
        {
            if (effect is T)
                return effect as T;
        }
        return null;
    }

    public void ClearAllEffects()
    {
        foreach (var effect in effects)
        {
            effect.OnExpire();
            effect.OnDetach();
        }
        effects.Clear();
    }
}