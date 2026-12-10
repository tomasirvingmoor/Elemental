using UnityEngine;

// Spec sec. 30: Freeze blocks movement, attacks and active actions THROUGH STATE,
// not scattered if (isFrozen) checks in every movement/AI system. This effect is the
// single authority; systems ask Combatant.CanPerformAction(). The Freeze aura itself
// stays in AuraController; EffectContainer owns this instance's lifecycle.
public class FreezeEffect : EffectInstance
{
    private SpriteRenderer targetRenderer;
    private Color originalColor = Color.white;
    private bool visualApplied;

    public FreezeEffect(Combatant source, Combatant target, float duration)
        : base(source, target, duration)
    {
        name = "Freeze";
    }

    // The special Freeze resistance is a boolean stat (user ruling 2026-12-02):
    // aura and visual still apply, only the action lock is skipped. Read live so
    // the answer follows stat changes during combat.
    public bool BlocksActions
    {
        get
        {
            if (!isActive)
                return false;
            if (target == null || target.stats == null)
                return false;
            return target.stats.GetStat(StatType.FreezeResistance) < 0.5f;
        }
    }

    public override void OnAttach()
    {
        base.OnAttach();
        ApplyVisual();
    }

    public override void OnExpire()
    {
        RestoreVisual();
        base.OnExpire();
    }

    public override void OnDetach()
    {
        RestoreVisual();
        base.OnDetach();
    }

    // EffectContainer calls OnExpire and OnDetach back to back on expiry, so the
    // restore must be idempotent.
    private void ApplyVisual()
    {
        if (visualApplied || target == null)
            return;
        targetRenderer = target.GetComponentInChildren<SpriteRenderer>();
        if (targetRenderer == null)
            return;
        originalColor = targetRenderer.color;
        targetRenderer.color = new Color(0.55f, 0.85f, 1f); // placeholder icy tint (TODO ART)
        visualApplied = true;
    }

    private void RestoreVisual()
    {
        if (!visualApplied || targetRenderer == null)
            return;
        targetRenderer.color = originalColor;
        visualApplied = false;
    }
}
