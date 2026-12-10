namespace Combat.Skills
{
    // Generic activation signals coming from the input side (Skill_Conteiner_Prompt
    // sec. 9). What an activation MEANS is decided per skill by its own behaviour -
    // there is no global Quick=Normal / Hold=Charged mapping.
    public enum SkillActivationKind
    {
        // Button released (a tap, or release below the hold threshold).
        Release,
        // Hold threshold reached - the skill may auto-activate without waiting
        // for the release.
        Hold
    }
}