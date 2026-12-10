using UnityEngine;

namespace Combat.Visuals.Weapon
{
    // Preset catalog of fire-sword trajectories (sec. 5-6, 19). This is data about
    // HOW the weapon moves; it deliberately contains no damage, element, stat or
    // weapon-identity knowledge (sec. 15). Another weapon would supply its own
    // preset list - WeaponAnimationController never changes.
    //
    // Local frame: Forward = locked facing direction, Right = perpendicular.
    // Local rotation 0 = the sprite is drawn pointing along Forward.
    public static class WeaponTrajectories
    {
        // TODO / BALANCE PLACEHOLDER: durations and swing extent.
        public const float NormalDuration = 0.25f;
        public const float ChargedDuration = 0.4f;
        public const float DodgeDuration = 0.35f;
        private const float SwingRadius = 1.2f;
        private const float ThrustDistance = 1.5f;

        // Normal 1: sweep right -> left across the front (sec. 6.1).
        public static readonly WeaponTrajectory Normal1 = new WeaponTrajectory
        {
            name = "Normal1",
            shape = TrajectoryShape.ArcSwing,
            localPoints = new[]
            {
                new Vector2(SwingRadius * 0.7f,  SwingRadius),
                new Vector2(SwingRadius,        SwingRadius * 0.35f),
                new Vector2(SwingRadius * 1.1f, 0f),
                new Vector2(SwingRadius,       -SwingRadius * 0.35f),
                new Vector2(SwingRadius * 0.7f, -SwingRadius)
            },
            localRotations = new[] { 55f, 25f, 0f, -25f, -55f },
            duration = NormalDuration,
            trailWidth = 0.05f,
            trailColor = new Color(1f, 0.55f, 0.1f, 0.6f)
        };

        // Normal 2: the mirror sweep left -> right (sec. 6.1), alternating with Normal1.
        public static readonly WeaponTrajectory Normal2 = new WeaponTrajectory
        {
            name = "Normal2",
            shape = TrajectoryShape.ArcSwing,
            localPoints = new[]
            {
                new Vector2(SwingRadius * 0.7f, -SwingRadius),
                new Vector2(SwingRadius,       -SwingRadius * 0.35f),
                new Vector2(SwingRadius * 1.1f, 0f),
                new Vector2(SwingRadius,        SwingRadius * 0.35f),
                new Vector2(SwingRadius * 0.7f,  SwingRadius)
            },
            localRotations = new[] { -55f, -25f, 0f, 25f, 55f },
            duration = NormalDuration,
            trailWidth = 0.05f,
            trailColor = new Color(1f, 0.55f, 0.1f, 0.6f)
        };

        // Charged attack: straight thrust along the locked facing direction (sec. 7).
        public static readonly WeaponTrajectory Charged = new WeaponTrajectory
        {
            name = "Charged",
            shape = TrajectoryShape.Thrust,
            localPoints = new[]
            {
                new Vector2(0.4f, 0f),
                new Vector2(ThrustDistance * 0.6f, 0f),
                new Vector2(ThrustDistance, 0f)
            },
            localRotations = new[] { 0f, 0f, 0f },
            duration = ChargedDuration,
            trailWidth = 0.07f,
            trailColor = new Color(1f, 0.4f, 0.05f, 0.75f)
        };

        // Dodge attack: straight thrust, direction = the roll direction (sec. 8).
        public static readonly WeaponTrajectory Dodge = new WeaponTrajectory
        {
            name = "Dodge",
            shape = TrajectoryShape.Thrust,
            localPoints = new[]
            {
                new Vector2(0.4f, 0f),
                new Vector2(ThrustDistance * 0.6f, 0f),
                new Vector2(ThrustDistance, 0f)
            },
            localRotations = new[] { 0f, 0f, 0f },
            duration = DodgeDuration,
            trailWidth = 0.07f,
            trailColor = new Color(1f, 0.4f, 0.05f, 0.75f)
        };

        public static WeaponTrajectory GetNormalAttack(int comboIndex)
        {
            return comboIndex % 2 == 0 ? Normal1 : Normal2;
        }
    }
}