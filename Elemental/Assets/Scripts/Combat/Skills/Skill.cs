namespace Combat.Skills
{
    // The RUNTIME instance of an equipped skill (sec. 24: Skill = what the player
    // can use; sec. 33: all mutable per-character state lives HERE, never in the
    // shared definition asset). Plain C# class - not a MonoBehaviour, not an
    // asset; one container owns its own instances, so two characters equipping
    // the same definition asset get fully isolated combo/cooldown/state.
    public class Skill
    {
        public SkillDefinition Definition { get; }

        // Shorthand the behaviour uses to reach its result parameters (sec. 12):
        // may be null for skills that deal no damage data.
        public SkillScalingData ScalingData => Definition.scalingData;

        // Built via CreateFromDefinition by the owner of the runtime instance
        // (SkillContainer for equipped skills, SkillResolver for overrides);
        // Behaviour stays null when the definition declares no factory.
        public SkillBehaviour Behaviour { get; }

        // Per-instance runtime state belongs here as skills need it (combo index
        // lives inside the behaviour, cooldown/temporary state would live next
        // to Behaviour if any skill grows one).
        private Skill(SkillDefinition definition, SkillBehaviour behaviour)
        {
            Definition = definition;
            Behaviour = behaviour;
        }

        // Single creation path (plan ruling 2026-12-10): one definition + its
        // stateless factory produce one isolated runtime instance. A null
        // factory is legal - the instance simply has no behaviour.
        public static Skill CreateFromDefinition(SkillDefinition definition)
        {
            if (definition == null)
                throw new System.ArgumentNullException(nameof(definition));

            var behaviour = definition.behaviourFactory != null
                ? definition.behaviourFactory.Create()
                : null;
            return new Skill(definition, behaviour);
        }

        // Decides AND performs (sec. 7, 25): whether this activation may run is
        // the behaviour's answer via CanExecute; the caller (resolver) decides
        // nothing about usability itself.
        public SkillExecutionResult TryUse(SkillActivationKind kind, SkillUseContext context)
        {
            return Behaviour != null
                ? Behaviour.TryUse(this, kind, context)
                : SkillExecutionResult.Nothing();
        }
    }
}