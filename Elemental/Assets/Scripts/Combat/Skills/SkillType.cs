namespace Combat.Skills
{
    // Skill_Conteiner_Prompt sec. 2: every skill has a type; weapon is an ordinary
    // skill with SkillType.Weapon - there is no parallel Weapon/Skill system.
    public enum SkillType
    {
        Weapon,
        Elemental,
        Dodge
    }
}