using System;
using UnityEngine;

// Built by the user request 2026-12-10 («создай систему скилл поинтов по аналогии со StaminaSystem»):
// a self-contained resource holder for skill points (SP), the common resource
// spent on combat skills. Analogy to StaminaSystem (Movement_Prompt sec. 2 shape):
// it never learns WHO spends its points (weapon skills, elemental skills) -
// consumers only call the API, UI only subscribes to OnSkillPointsChanged.
// The user specified max SP = 100 and the 25/50/75 test costs; regeneration
// values were NOT specified, so the defaults mirror StaminaSystem's serialized
// values (user ruling 2026-12-14: «добавь регенерацию sp по подобию стамины» -
// same shape: delay after a spend, rate per second, extra delay when emptied).
public class SkillPointSystem : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float maxSkillPoints = 100f;
    [SerializeField] private float regenerationPerSecond = 20f;
    [SerializeField] private float regenerationDelay = 1.5f;

    [Tooltip("Added on top of regenerationDelay when a spend empties the bar (same exhaustion shape as StaminaSystem).")]
    [SerializeField] private float exhaustionExtraDelay = 1f;

    private float currentSkillPoints;

    // Counts down while regen is suppressed; regeneration starts when it reaches zero.
    private float regenerationTimer;

    public event Action<float, float> OnSkillPointsChanged;

    public float Current => currentSkillPoints;
    public float Max => maxSkillPoints;

    private void Awake()
    {
        currentSkillPoints = maxSkillPoints;
    }

    private void Update()
    {
        if (currentSkillPoints >= maxSkillPoints)
            return;

        if (regenerationTimer > 0f)
        {
            regenerationTimer -= Time.deltaTime;
            return;
        }

        currentSkillPoints = Mathf.Min(maxSkillPoints, currentSkillPoints + regenerationPerSecond * Time.deltaTime);
        OnSkillPointsChanged?.Invoke(currentSkillPoints, maxSkillPoints);
    }

    public bool HasSkillPoints(float amount)
    {
        return currentSkillPoints >= amount;
    }

    public bool TryConsumeSkillPoints(float amount)
    {
        if (currentSkillPoints < amount)
            return false;

        currentSkillPoints = Mathf.Max(0f, currentSkillPoints - amount);
        regenerationTimer = regenerationDelay;

        if (currentSkillPoints == 0f)
            regenerationTimer += exhaustionExtraDelay;

        OnSkillPointsChanged?.Invoke(currentSkillPoints, maxSkillPoints);
        return true;
    }
}