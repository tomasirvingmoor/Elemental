using UnityEngine;

namespace Combat.Skills.FireSword
{
    // Sec. 9, 37: the fire sword decides what each activation means -
    //   Release below the hold threshold -> Normal attack (its own combo);
    //   Hold threshold reached           -> Charged attack (auto-launch);
    //   Release during a roll            -> Dodge attack.
    // No global Quick/Hold/Dodge meanings exist elsewhere (sec. 9). The combo
    // state lives HERE, per runtime Skill instance (sec. 10, 33) - never in
    // PlayerCombat and never in any shared asset.
    public class FireSwordBehaviour : SkillBehaviour
    {
        // Assigned by the wiring owner (stage D scene work): sec. 29 - the
        // behaviour coordinates parts without spawning or resolving GameObjects.
        public ISkillVisual visual;

        private int comboIndex;
        private bool chargedLaunched;

        // Sec. 6.1/37: the fire sword's normal combo is two moves long, so a
        // hit picks its scaling entry by combo parity: even index -> normal1,
        // odd -> normal2. A future N-move combo only extends this selector
        // (user ruling 2026-12-10: no arbitrary-length combo system yet, but
        // nothing here may block one later).
        private const int NormalComboLength = 2;

        // Sec. 26: charged attacks spend stamina through the EXISTING system
        // only (sec. 30, via SkillUseContext.Stamina); normal/dodge cost comes
        // from the scaling entry data and stays free unless the asset says so.
        public override float HoldThreshold => 0.5f;

        public override SkillExecutionResult TryUse(Skill skill, SkillActivationKind kind, SkillUseContext context)
        {
            if (kind != SkillActivationKind.Release)
                return SkillExecutionResult.Nothing();

            if (context != null && context.IsDodging)
                return ExecuteDodge(skill, context);
            return ExecuteNormal(skill, context);
        }

        // Called by the resolver while the button stays held; auto-launches
        // exactly once at the threshold (user ruling 2026-12-08 preserved). A
        // rejected hold (e.g. no stamina) does NOT consume the press - the flag
        // stays down so a later frame may still launch if the resource returns.
        public override SkillExecutionResult HoldTimePassed(Skill skill, SkillUseContext context)
        {
            if (chargedLaunched)
                return SkillExecutionResult.Nothing();

            var result = ExecuteCharged(skill, context);
            if (result.Status == SkillExecutionStatus.Executed ||
                result.Status == SkillExecutionStatus.OverrideExecuted)
                chargedLaunched = true;
            return result;
        }

        // Reset between presses so the next tap is a fresh charge attempt.
        public override void BeginPress()
        {
            chargedLaunched = false;
        }

        // Sec. 6.1/37: Normal 1 -> Normal 2 -> repeat; index advances only when
        // the launch actually happened. Parameters AND stamina cost come from
        // the entry selected by parity (user ruling 2026-12-10).
        private SkillExecutionResult ExecuteNormal(Skill skill, SkillUseContext context)
        {
            var scaling = skill.ScalingData;
            var entry = scaling != null
                ? (comboIndex % NormalComboLength == 0 ? scaling.normal1 : scaling.normal2)
                : null;
            if (entry != null)
            {
                if (entry.staminaCost > 0f && !TrySpendStamina(context, entry.staminaCost))
                    return SkillExecutionResult.Reject(SkillRejectionReason.NotEnoughStamina);
                // DamageRequest formation belongs to the future hitbox stage (§14);
                // CreateDamageData already produces the correct runtime object.
            }

            PlayVisual(SkillVisualRequest.NormalCombo(comboIndex, DirectionOf(context)));
            comboIndex++;
            Launch(skill, SkillActivationKind.Release);
            return SkillExecutionResult.Ok();
        }

        private SkillExecutionResult ExecuteCharged(Skill skill, SkillUseContext context)
        {
            var entry = skill.ScalingData != null ? skill.ScalingData.charged : null;
            if (entry != null && entry.staminaCost > 0f && !TrySpendStamina(context, entry.staminaCost))
                return SkillExecutionResult.Reject(SkillRejectionReason.NotEnoughStamina);

            PlayVisual(SkillVisualRequest.Charged(DirectionOf(context)));
            Launch(skill, SkillActivationKind.Hold);
            return SkillExecutionResult.Ok();
        }

        // Sec. 31, 37: dodge replays along the ROLL direction, never facing.
        private SkillExecutionResult ExecuteDodge(Skill skill, SkillUseContext context)
        {
            var entry = skill.ScalingData != null ? skill.ScalingData.dodge : null;
            if (entry != null && entry.staminaCost > 0f && !TrySpendStamina(context, entry.staminaCost))
                return SkillExecutionResult.Reject(SkillRejectionReason.NotEnoughStamina);

            PlayVisual(SkillVisualRequest.Dodge(context.RollDirection));
            Launch(skill, SkillActivationKind.Release);
            return SkillExecutionResult.Ok();
        }

        private static bool TrySpendStamina(SkillUseContext context, float cost)
        {
            return context != null && context.Stamina != null && context.Stamina.TryConsumeStamina(cost);
        }

        private static Vector2 DirectionOf(SkillUseContext context)
        {
            return context != null ? context.Direction : UnityEngine.Vector2.right;
        }

        private void PlayVisual(SkillVisualRequest request)
        {
            visual?.Play(request);
        }
    }
}