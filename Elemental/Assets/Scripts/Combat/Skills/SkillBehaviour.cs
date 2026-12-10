namespace Combat.Skills
{
    // The gameplay behaviour of one skill (sec. 15, 29): decides WHICH action an
    // activation maps to (sec. 9 - no global Quick/Hold/Dodge meanings), owns the
    // skill's combo state (sec. 10) and answers whether the action may run
    // (sec. 25). Plain class, not MonoBehaviour: future stages reuse existing
    // systems from the context/services instead of spawning GameObjects here.
    public abstract class SkillBehaviour
    {
        // Called by the input layer when the activating button goes down, so a
        // behaviour can reset per-press state (e.g. the fire sword's charge flag).
        public virtual void BeginPress() { }

        // Decide and execute in one step (sec. 25): a rejection means nothing ran.
        public abstract SkillExecutionResult TryUse(Skill skill, SkillActivationKind kind, SkillUseContext context);

        // Optional hold-threshold support for behaviours that auto-launch on hold
        // (e.g. the fire sword's charged attack). Null threshold = never holds;
        // HoldTimePassed is then only called by behaviours that opted in.
        public virtual float HoldThreshold => 0f;

        // Called once per frame while the activating input stays held (by the
        // input layer / stage D). Returns the same result shape as TryUse.
        public virtual SkillExecutionResult HoldTimePassed(Skill skill, SkillUseContext context) =>
            SkillExecutionResult.Nothing();

        // Raised when an action launches so listeners (future hitbox/damage,
        // visual wiring) can react without polling.
        public event System.Action<Skill, SkillActivationKind> OnActionLaunched;

        protected void Launch(Skill skill, SkillActivationKind kind)
        {
            OnActionLaunched?.Invoke(skill, kind);
        }
    }
}