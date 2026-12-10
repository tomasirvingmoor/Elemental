using System;
using UnityEngine;

// Movement_Prompt sec. 2: a self-contained resource holder. It never learns who
// spends stamina (movement, weapons, skills) — consumers only call the API,
// UI only subscribes to OnStaminaChanged.
public class StaminaSystem : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float regenerationPerSecond = 20f;
    [SerializeField] private float regenerationDelay = 1.5f;

    [Tooltip("Added on top of regenerationDelay when a spend empties the bar (Movement_Prompt sec. 2, exhaustion).")]
    [SerializeField] private float exhaustionExtraDelay = 1f;

    private float currentStamina;

    // Counts down while regen is suppressed; regeneration starts when it reaches zero.
    private float regenerationTimer;

    public event Action<float, float> OnStaminaChanged;

    public float Current => currentStamina;
    public float Max => maxStamina;

    private void Awake()
    {
        currentStamina = maxStamina;
    }

    private void Update()
    {
        if (currentStamina >= maxStamina)
            return;

        if (regenerationTimer > 0f)
        {
            regenerationTimer -= Time.deltaTime;
            return;
        }

        currentStamina = Mathf.Min(maxStamina, currentStamina + regenerationPerSecond * Time.deltaTime);
        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }

    public bool HasStamina(float amount)
    {
        return currentStamina >= amount;
    }

    public bool TryConsumeStamina(float amount)
    {
        if (currentStamina < amount)
            return false;

        currentStamina = Mathf.Max(0f, currentStamina - amount);
        regenerationTimer = regenerationDelay;

        if (currentStamina == 0f)
            regenerationTimer += exhaustionExtraDelay;

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
        return true;
    }
}
