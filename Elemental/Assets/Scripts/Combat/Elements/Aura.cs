using System;

public class Aura
{
    public AuraType auraType;
    public Element reactionElement;
    public float duration;
    public DateTime appliedTime;
    
    public Aura()
    {
        this.auraType = AuraType.None;
        this.reactionElement = default;
        this.duration = 0f;
        this.appliedTime = DateTime.Now;
    }
    
    public Aura(AuraType auraType, Element reactionElement, float duration)
    {
        this.auraType = auraType;
        this.reactionElement = reactionElement;
        this.duration = duration;
        this.appliedTime = DateTime.Now;
    }
    
    public bool IsActive()
    {
        if (auraType == AuraType.None || duration <= 0)
            return false;
            
        float elapsed = (float)(DateTime.Now - appliedTime).TotalSeconds;
        return elapsed < duration;
    }
    
    public float GetRemainingTime()
    {
        if (auraType == AuraType.None || duration <= 0)
            return 0f;
            
        float elapsed = (float)(DateTime.Now - appliedTime).TotalSeconds;
        return Math.Max(0, duration - elapsed);
    }
    
    public void Refresh(float newDuration)
    {
        this.duration = newDuration;
        this.appliedTime = DateTime.Now;
    }
}