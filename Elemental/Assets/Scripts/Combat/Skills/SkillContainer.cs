using System;
using System.Collections.Generic;

namespace Combat.Skills
{
    // Skill_Conteiner_Prompt sec. 3-7: the equipment container - the access point
    // to equipped skills. It validates types technically (sec. 4), swaps skills
    // atomically (sec. 6) and nothing else: no gameplay logic, no knowledge of
    // how any particular skill works (sec. 5), no use-condition checks - that is
    // the Skill/Behaviour's job via CanExecute (sec. 7, 25).
    //
    // Ownership model (plan ruling 2026-12-10): the container owns the RUNTIME
    // instances. SetSkill asks the definition's behaviour factory to create a
    // Skill instance per character and stores it; the shared definition asset is
    // never mutated and never carries per-character state (sec. 33). Two
    // containers equipping the same definition get fully isolated instances.
    public class SkillContainer
    {
        private readonly Dictionary<SkillSlotType, SkillDefinition> definitions =
            new Dictionary<SkillSlotType, SkillDefinition>();
        private readonly Dictionary<SkillSlotType, Skill> runtimeSkills =
            new Dictionary<SkillSlotType, Skill>();

        // Raised after a slot successfully changes (null skill on unequip), so
        // listeners can react without polling. The container itself never acts
        // on skill content.
        public event Action<SkillSlotType, SkillDefinition> OnSkillEquipped;

        // Equipped definition assets (the config side, sec. 5 access points).
        public SkillDefinition GetSkill(SkillSlotType slot)
        {
            return definitions.TryGetValue(slot, out var def) ? def : null;
        }

        public SkillDefinition GetWeaponSkill() => GetSkill(SkillSlotType.Weapon);
        public SkillDefinition GetElementalSkill(int index) =>
            GetSkill(ElementalSlot(index));
        public SkillDefinition GetDodgeSkill() => GetSkill(SkillSlotType.Dodge);

        // Runtime instances (stage B): what the resolver executes. Same slot
        // keys as GetSkill; null when the slot is empty or its definition has
        // no behaviour factory yet.
        public Skill GetRuntimeSkill(SkillSlotType slot)
        {
            return runtimeSkills.TryGetValue(slot, out var skill) ? skill : null;
        }

        // Atomic (sec. 6): an incompatible or invalid request is rejected with
        // false and leaves the slot exactly as it was. Passing null unequips.
        public bool SetSkill(SkillSlotType slot, SkillDefinition skill)
        {
            if (!Enum.IsDefined(typeof(SkillSlotType), slot))
                return false;

            if (skill != null && !SkillSlots.Accepts(slot, skill.skillType))
                return false;

            if (skill == null)
            {
                definitions.Remove(slot);
                runtimeSkills.Remove(slot);
            }
            else
            {
                definitions[slot] = skill;
                runtimeSkills[slot] = Skill.CreateFromDefinition(skill);
            }

            OnSkillEquipped?.Invoke(slot, skill);
            return true;
        }

        private static SkillSlotType ElementalSlot(int index)
        {
            switch (index)
            {
                case 1: return SkillSlotType.Elemental1;
                case 2: return SkillSlotType.Elemental2;
                case 3: return SkillSlotType.Elemental3;
                default: throw new ArgumentOutOfRangeException(nameof(index), "Elemental slot index must be 1-3.");
            }
        }
    }
}