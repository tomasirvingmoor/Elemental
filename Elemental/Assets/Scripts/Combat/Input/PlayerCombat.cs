using UnityEngine;
using UnityEngine.InputSystem;
using Combat.Skills;
using Combat.Skills.FireSword;

// Sec. 8: a THIN input layer. It knows only "use the weapon slot" - which actions
// exist (Normal 1 / Normal 2 / Charged / Dodge), what hold means and where combo
// state lives are decided by the equipped skill's behaviour (sec. 9, 10). This
// component never picks trajectories, never reads mouse position after a launch
// and never stores per-skill state (sec. 3, 16 of the original design; superseded
// by Skill_Conteiner_Prompt sec. 8-10 in stage D).
public class PlayerCombat : MonoBehaviour
{
    [Tooltip("Skill system bridge for this character (container + resolver + context sources).")]
    [SerializeField] private SkillInput skillInput;

    private void Awake()
    {
        if (skillInput == null)
            skillInput = GetComponent<SkillInput>();
        if (skillInput == null)
            Debug.LogError($"{name}: no SkillInput found - attacks will not work.", this);
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || skillInput == null)
            return;

        if (mouse.leftButton.wasPressedThisFrame)
            skillInput.UsePress(SkillSlotType.Weapon);
        else if (mouse.leftButton.isPressed)
            skillInput.TickHold(SkillSlotType.Weapon);
        else if (mouse.leftButton.wasReleasedThisFrame)
            skillInput.UseRelease(SkillSlotType.Weapon);
    }
}