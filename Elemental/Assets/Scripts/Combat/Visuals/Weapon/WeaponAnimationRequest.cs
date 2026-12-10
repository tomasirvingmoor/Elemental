using UnityEngine;

namespace Combat.Visuals.Weapon
{
    // What a single attack launch carries (sec. 16). The direction is locked here,
    // at launch, and never changes afterwards - the replaying system must not read
    // the mouse again (sec. 3, 20).
    public class WeaponAnimationRequest
    {
        public WeaponTrajectory Trajectory;

        // Locked direction at the moment the attack started.
        // Normal/Charged: PlayerFacing.FacingDirection at button release.
        // Dodge: the roll direction from PlayerMovement (sec. 8).
        public Vector2 DirectionAtStart;

        // Which normal-attack animation to play (sec. 6.1). Only used for normals.
        public int ComboIndex;

        public float Duration => Trajectory != null ? Trajectory.duration : 0f;
    }
}