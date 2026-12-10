using UnityEngine;
using TMPro;

// Movement_Prompt sec. 2 rule: UI subscribes to OnStaminaChanged itself and never
// creates a StaminaSystem -> UI reference. The reference here points the other way
// (UI -> system, assigned in the Inspector or by test code).
public class StaminaUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text staminaText;

    private StaminaSystem staminaSystem;

    private void Awake()
    {
        if (staminaText == null)
        {
            Debug.LogError($"{name}: no Text reference assigned - stamina will not be displayed.", this);
            return;
        }

        staminaSystem = GetComponentInParent<StaminaSystem>();
        if (staminaSystem == null)
        {
            Debug.LogError($"{name}: no StaminaSystem found on this object or its parents.", this);
            return;
        }

        staminaSystem.OnStaminaChanged += HandleStaminaChanged;
        Refresh(staminaSystem.Current, staminaSystem.Max);
    }

    private void OnDestroy()
    {
        if (staminaSystem != null)
            staminaSystem.OnStaminaChanged -= HandleStaminaChanged;
    }

    private void HandleStaminaChanged(float current, float max)
    {
        Refresh(current, max);
    }

    private void Refresh(float current, float max)
    {
        staminaText.text = $"{Mathf.RoundToInt(current)}/{Mathf.RoundToInt(max)}";
    }
}