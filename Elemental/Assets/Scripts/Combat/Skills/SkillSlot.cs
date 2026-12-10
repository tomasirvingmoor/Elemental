namespace Combat.Skills
{
    // Skill_Conteiner_Prompt sec. 3-4: the five equipment slots. Any elemental
    // skill fits any of the three elemental slots.
    public enum SkillSlotType
    {
        Weapon,
        Elemental1,
        Elemental2,
        Elemental3,
        Dodge
    }

    // Slot -> allowed SkillType mapping (sec. 4). The switch is the single place
    // that encodes the restriction - adding a slot or type touches only here, no
    // if/else chains elsewhere (sec. 2 extensibility requirement).
    public static class SkillSlots
    {
        public static bool Accepts(SkillSlotType slot, SkillType type)
        {
            switch (slot)
            {
                case SkillSlotType.Weapon: return type == SkillType.Weapon;
                case SkillSlotType.Elemental1:
                case SkillSlotType.Elemental2:
                case SkillSlotType.Elemental3: return type == SkillType.Elemental;
                case SkillSlotType.Dodge: return type == SkillType.Dodge;
                default: return false;
            }
        }
    }
}