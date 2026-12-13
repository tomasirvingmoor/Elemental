namespace Combat.Skills
{
    public enum SkillExecutionStatus
    {
        // The action ran (or was launched).
        Executed,
        // The skill exists but refused this activation; Rejection says why.
        Rejected,
        // No skill / no action for this activation kind - nothing to run.
        NothingToExecute,
        // A temporary override matched and consumed itself instead of the skill.
        OverrideExecuted
    }

    public enum SkillRejectionReason
    {
        Cooldown,
        NotEnoughStamina,
        NotEnoughSkillPoints,
        InvalidState,
        Blocked
    }

    public struct SkillExecutionResult
    {
        public readonly SkillExecutionStatus Status;
        public readonly SkillRejectionReason? Rejection;

        private SkillExecutionResult(SkillExecutionStatus status, SkillRejectionReason? rejection)
        {
            Status = status;
            Rejection = rejection;
        }

        public static SkillExecutionResult Ok() => new SkillExecutionResult(SkillExecutionStatus.Executed, null);
        public static SkillExecutionResult Reject(SkillRejectionReason reason) =>
            new SkillExecutionResult(SkillExecutionStatus.Rejected, reason);
        public static SkillExecutionResult Nothing() => new SkillExecutionResult(SkillExecutionStatus.NothingToExecute, null);
        public static SkillExecutionResult FromOverride() => new SkillExecutionResult(SkillExecutionStatus.OverrideExecuted, null);
    }

    // A use attempt as the input layer sees it: which slot was used and what the
    // resolver decided to do about it (sec. 24: Skill = what is available,
    // Action = what concretely happened).
    public struct SkillUseAttempt
    {
        public readonly SkillSlotType Slot;
        public readonly SkillExecutionResult Result;

        private SkillUseAttempt(SkillSlotType slot, SkillExecutionResult result)
        {
            Slot = slot;
            Result = result;
        }

        public static SkillUseAttempt Of(SkillSlotType slot, SkillExecutionResult result) =>
            new SkillUseAttempt(slot, result);
    }
}