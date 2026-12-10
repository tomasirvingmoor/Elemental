using UnityEngine;
using Combat.Visuals.Weapon;

namespace Combat.Skills
{
    // Which visual action a Launch request plays back. Carries only the choice -
    // never scaling, element or stamina data (sec. 27).
    public enum SkillActionVisual
    {
        NormalCombo,
        Charged,
        Dodge
    }

    // What the behaviour asks Visual to play (ISkillVisual input, sec. 11):
    // which action and where the swing starts from. The dodge variant must be
    // built with IsDodging + RollDirection filled from the use context (sec. 31).
    public readonly struct SkillVisualRequest
    {
        public readonly SkillActionVisual Action;
        public readonly int ComboIndex;   // used by NormalCombo only
        public readonly bool IsDodging;   // true -> playback uses RollDirection
        public readonly Vector2 Direction;
        public readonly Vector2 RollDirection;

        private SkillVisualRequest(SkillActionVisual action, int comboIndex,
            bool isDodging, Vector2 direction, Vector2 rollDirection)
        {
            Action = action;
            ComboIndex = comboIndex;
            IsDodging = isDodging;
            Direction = direction;
            RollDirection = rollDirection;
        }

        public static SkillVisualRequest NormalCombo(int comboIndex, Vector2 direction) =>
            new SkillVisualRequest(SkillActionVisual.NormalCombo, comboIndex, false, direction, default);

        public static SkillVisualRequest Charged(Vector2 direction) =>
            new SkillVisualRequest(SkillActionVisual.Charged, 0, false, direction, default);

        public static SkillVisualRequest Dodge(Vector2 rollDirection) =>
            new SkillVisualRequest(SkillActionVisual.Dodge, 0, true, default, rollDirection);
    }

    // First ISkillVisual implementation (stage C, plan ruling 2026-12-10): wraps
    // the EXISTING WeaponAnimationController lerp-replay instead of replacing it.
    // Sec. 32's Animator-based visual arrives later (user ruling: animations are
    // deferred) and swaps in behind this same interface - nothing upstream changes.
    //
    // Sec. 27: knows only trajectories/directions - never scaling, element or
    // stamina data. Fire-sword preset mapping lives here; other weapons supply
    // their own visual implementation.
    public class TrajectoryWeaponVisual : ISkillVisual
    {
        private readonly WeaponAnimationController controller;

        public TrajectoryWeaponVisual(WeaponAnimationController controller)
        {
            this.controller = controller;
        }

        public void Play(SkillVisualRequest request)
        {
            if (controller == null)
                return;

            WeaponTrajectory trajectory;
            switch (request.Action)
            {
                case SkillActionVisual.Charged:
                    trajectory = WeaponTrajectories.Charged;
                    break;
                case SkillActionVisual.Dodge:
                    trajectory = WeaponTrajectories.Dodge;
                    break;
                default:
                    trajectory = WeaponTrajectories.GetNormalAttack(request.ComboIndex);
                    break;
            }

            // Sec. 31: dodge replays along the roll direction, everything else
            // along the locked launch direction.
            Vector2 direction = request.IsDodging ? request.RollDirection : request.Direction;

            controller.Play(new WeaponAnimationRequest
            {
                Trajectory = trajectory,
                DirectionAtStart = direction,
                ComboIndex = request.ComboIndex
            });
        }
    }
}