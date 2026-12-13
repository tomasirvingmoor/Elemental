using UnityEngine;
using UnityEngine.InputSystem;
using Combat.Skills;
using Combat.Skills.FireSword;

namespace Combat.Test
{
    // Sec. 38 TEST ONLY (user request 2026-12-10): binds the three elemental
    // slots to keyboard digits 1/2/3 and turns key presses into slot uses via
    // SkillInput channels. Slot 1 = the §38 temporary trigger: pressing it creates
    // the TemporaryHydroWeaponStrike override rule for the NEXT Weapon use.
    public class SkillKeybindTest : MonoBehaviour
    {
        [SerializeField] private SkillInput skillInput;

        private void Awake()
        {
            if (skillInput == null)
                skillInput = GetComponentInParent<SkillInput>();
            if (skillInput == null)
                Debug.LogError($"{name}: no SkillInput found - keybinds will not work.", this);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || skillInput == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame)
                UseElemental(SkillSlotType.Elemental1);
            else if (keyboard.digit2Key.wasPressedThisFrame)
                UseElemental(SkillSlotType.Elemental2);
            else if (keyboard.digit3Key.wasPressedThisFrame)
                UseElemental(SkillSlotType.Elemental3);
        }

        private void UseElemental(SkillSlotType slot)
        {
            if (slot == SkillSlotType.Elemental1)
                RegisterTemporaryHydroStrike();
            skillInput.UsePress(slot);
            skillInput.UseRelease(slot);
        }

        // Sec. 19-21: the "Hydro Skill" of the §38 test is exactly this rule — a
        // temporary override that replaces the NEXT Weapon activation without
        // ever touching the container. Single use, then it expires on its own.
        private void RegisterTemporaryHydroStrike()
        {
            var definition = ScriptableObject.CreateInstance<SkillDefinition>();
            definition.skillName = "TemporaryHydroWeaponStrike";
            definition.skillType = SkillType.Weapon;
            definition.behaviourFactory =
                ScriptableObject.CreateInstance<Combat.Skills.Test.TemporaryHydroWeaponStrikeFactory>();

            skillInput.Resolver.AddOverride(definition, SkillActivationKind.Release,
                SkillOverrideScope.SingleSlot, SkillSlotType.Weapon, 1);
        }
    }
}