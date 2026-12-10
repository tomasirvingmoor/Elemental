using UnityEngine;

public class Combatant : MonoBehaviour
{
    [Header("Faction")]
    public CombatFaction faction;

    [Header("Stats")]
    public StatContainer stats;

    [Header("Aura System")]
    public AuraController auraController;

    [Header("Effect System")]
    public EffectContainer effectContainer;

    [Header("Targeting")]
    public TargetingData targetingData;

    // CurrentHP is separate from StatType.HP: the HP stat (Base + flat + percent)
    // is MaxHP; damage moves CurrentHP only (spec sec. 6).
    private float currentHP;
    private bool currentHPInitialized;
    private bool deathAnnounced;

    private void Awake()
    {
        InitializeComponents();
    }

    private void Update()
    {
        auraController?.Tick();
    }

    protected virtual void InitializeComponents()
    {
        stats = new StatContainer(this);
        auraController = new AuraController(this);
        effectContainer = GetComponent<EffectContainer>();
        if (effectContainer == null)
            effectContainer = gameObject.AddComponent<EffectContainer>();

        targetingData = new TargetingData(this);
    }

    public float MaxHP
    {
        get { return stats != null ? stats.GetStat(StatType.HP) : 0f; }
    }

    public float CurrentHP
    {
        get
        {
            if (!currentHPInitialized)
                ResetHealth();
            return currentHP;
        }
    }

    public bool IsDead
    {
        get { return currentHPInitialized && currentHP <= 0f; }
    }

    public void ResetHealth()
    {
        currentHP = MaxHP;
        currentHPInitialized = true;
        deathAnnounced = false;
    }

    // Returns the amount of HP actually removed (0 if the hit did not reduce HP).
    public float AdjustCurrentHP(float amount)
    {
        if (!currentHPInitialized)
            ResetHealth();

        float old = currentHP;
        currentHP = Mathf.Clamp(currentHP + amount, 0f, MaxHP);
        float removed = old - currentHP;

        if (currentHP <= 0f && !deathAnnounced)
        {
            deathAnnounced = true;
            CombatEventManager.Instance.TriggerCombatantDeath(this);
            Die();
        }

        return removed;
    }

    public virtual void TakeDamage(DamageRequest request)
    {
        // Damage is applied by DamageManager; kept as an overridable hook.
    }

    // Spec sec. 30: the frozen state lives in FreezeEffect; every action system
    // (player input, AI, future skills/dashes) asks this one gate instead of
    // checking aura types itself.
    public bool CanPerformAction()
    {
        if (IsDead)
            return false;

        var freeze = effectContainer != null ? effectContainer.GetEffect<FreezeEffect>() : null;
        return freeze == null || !freeze.BlocksActions;
    }

    public virtual void Die()
    {
        Debug.Log($"{gameObject.name} has died.");
    }
}