using UnityEngine;

namespace Combat.Visuals.Weapon
{
    // The DESCRIPTION of a weapon trajectory: what it should do, in the weapon-local
    // coordinate frame (sec. 10-11). Points are offsets in local space -
    // Forward * distance + Right * offset - and are transformed to world space by
    // the replaying controller using the attack's locked facing direction.
    // The trajectory knows nothing about weapons, damage, elements or stats.
    [System.Serializable]
    public class WeaponTrajectory
    {
        public string name;
        public TrajectoryShape shape;

        // Local-space path the weapon tip travels through, relative to the player.
        // The first point is where the weapon appears, the last is where it disappears.
        public Vector2[] localPoints;

        // Rotation of the weapon sprite (degrees around Z) at each local point.
        // 0 = sprite's own orientation; the replaying controller adds the locked
        // facing angle on top, so one trajectory works for every facing (sec. 4).
        public float[] localRotations;

        public float duration = 0.5f;

        // TODO / BALANCE PLACEHOLDER: trail look.
        public float trailWidth = 0.06f;
        public Color trailColor = new Color(1f, 0.55f, 0.1f, 0.6f);

        public Vector2 LocalPoint(int index)
        {
            return localPoints[index];
        }

        public float LocalRotation(int index)
        {
            return localRotations[index];
        }

        public bool IsValid()
        {
            return localPoints != null && localPoints.Length >= 2
                && localRotations != null && localRotations.Length == localPoints.Length;
        }
    }
}