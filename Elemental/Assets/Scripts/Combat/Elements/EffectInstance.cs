using UnityEngine;

public abstract class EffectInstance
{
    protected Combatant source;
    protected Combatant target;
    protected float duration;
    protected float remainingTime;
    protected string name;
    protected bool isActive;

    public EffectInstance(Combatant source, Combatant target, float duration)
    {
        this.source = source;
        this.target = target;
        this.duration = duration;
        this.remainingTime = duration;
        this.name = "Effect";
        this.isActive = true;
    }

    public virtual void OnAttach()
    {
        Debug.Log($"Effect '{name}' attached to {target?.name}");
    }

    public virtual void OnUpdate(float deltaTime)
    {
        if (isActive)
        {
            remainingTime -= deltaTime;
            if (remainingTime <= 0)
            {
                OnExpire();
            }
        }
    }

    public virtual void OnExpire()
    {
        isActive = false;
        Debug.Log($"Effect '{name}' expired on {target?.name}");
    }

    public virtual void OnDetach()
    {
        isActive = false;
        Debug.Log($"Effect '{name}' detached from {target?.name}");
    }

    public virtual void Refresh(EffectInstance newEffect)
    {
        this.remainingTime = newEffect.duration;
        Debug.Log($"Effect '{name}' refreshed on {target?.name}");
    }

    public bool IsExpired()
    {
        return remainingTime <= 0 || !isActive;
    }

    public float GetRemainingTime()
    {
        return remainingTime;
    }

    public string GetName()
    {
        return name;
    }

    public Combatant GetSource()
    {
        return source;
    }

    public Combatant GetTarget()
    {
        return target;
    }
}
