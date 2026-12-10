using UnityEngine;

namespace Combat.Visuals.Weapon
{
    // The REPLAYING side of the weapon animation (sec. 10, 12). Takes a
    // WeaponAnimationRequest, spawns a temporary weapon visual, moves it along the
    // trajectory and destroys it afterwards. It never reads the mouse or
    // PlayerFacing - the request's locked direction is the only source (sec. 3, 13).
    //
    // The local trajectory frame: Forward = locked direction, Right = perpendicular.
    // World point = playerPos + Forward * p.x + Right * p.y.
    //
    // No hitboxes, no damage, no element/stat knowledge of any kind (sec. 14, 15).
    public class WeaponAnimationController : MonoBehaviour
    {
        [Tooltip("Sprite shown for the moving weapon.")]
        [SerializeField] private Sprite weaponSprite;

        private WeaponTrajectory trajectory;
        private Transform weaponTransform;
        private TrailRenderer trail;

        private float elapsedTime;
        private float duration;
        private Vector2 forward;
        private Vector2 right;
        private Vector3 origin;
        private bool isPlaying;

        public void Play(WeaponAnimationRequest request)
        {
            if (request == null || request.Trajectory == null || !request.Trajectory.IsValid())
            {
                Debug.LogError($"{name}: invalid weapon animation request.", this);
                return;
            }

            if (isPlaying)
                StopCurrent();

            trajectory = request.Trajectory;
            duration = request.Duration;
            elapsedTime = 0f;

            // Local frame locked from the request's direction (sec. 3, 11, 13).
            forward = request.DirectionAtStart.normalized;
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector2.right;
            right = new Vector2(-forward.y, forward.x);

            origin = transform.position;

            SpawnWeaponVisual();
            isPlaying = true;
        }

        private void Update()
        {
            if (!isPlaying)
                return;

            elapsedTime += Time.deltaTime;

            if (elapsedTime >= duration)
            {
                StopCurrent();
                return;
            }

            MoveWeapon(elapsedTime / duration);
        }

        private void MoveWeapon(float normalizedTime)
        {
            if (weaponTransform == null)
                return;

            Vector2 local = EvaluateLocalPoint(normalizedTime);
            weaponTransform.position = origin + (Vector3)(forward * local.x + right * local.y);

            float angle = Atan2Deg(forward.y, forward.x) + EvaluateLocalRotation(normalizedTime);
            weaponTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // Linear interpolation between the trajectory's control points. The same
        // mechanism replays any shape (sec. 9): the data describes the path, this
        // method only walks it.
        private Vector2 EvaluateLocalPoint(float normalizedTime)
        {
            int last = trajectory.localPoints.Length - 1;
            float scaled = Mathf.Clamp01(normalizedTime) * last;
            int index = Mathf.Min(Mathf.FloorToInt(scaled), last - 1);
            return Vector2.LerpUnclamped(trajectory.localPoints[index], trajectory.localPoints[index + 1], scaled - index);
        }

        private float EvaluateLocalRotation(float normalizedTime)
        {
            int last = trajectory.localRotations.Length - 1;
            float scaled = Mathf.Clamp01(normalizedTime) * last;
            int index = Mathf.Min(Mathf.FloorToInt(scaled), last - 1);
            return Mathf.LerpUnclamped(trajectory.localRotations[index], trajectory.localRotations[index + 1], scaled - index);
        }

        private void SpawnWeaponVisual()
        {
            var weaponObject = new GameObject("WeaponVisual");
            weaponObject.transform.SetParent(transform, false);
            weaponTransform = weaponObject.transform;

            var renderer = weaponObject.AddComponent<SpriteRenderer>();
            if (weaponSprite != null)
                renderer.sprite = weaponSprite;
            renderer.sortingOrder = 10;

            // Purely visual trail (sec. 12): not part of any combat logic.
            trail = weaponObject.AddComponent<TrailRenderer>();
            trail.time = 0.12f;
            trail.startWidth = trajectory.trailWidth;
            trail.endWidth = 0f;
            trail.numCornerVertices = 4;
            trail.startColor = trajectory.trailColor;
            trail.endColor = new Color(trajectory.trailColor.r, trajectory.trailColor.g, trajectory.trailColor.b, 0f);
        }

        private void StopCurrent()
        {
            isPlaying = false;
            if (weaponTransform != null)
                Destroy(weaponTransform.gameObject);
            weaponTransform = null;
            trail = null;
        }

        private static float Atan2Deg(float y, float x)
        {
            return Mathf.Atan2(y, x) * Mathf.Rad2Deg;
        }

        private void OnDestroy()
        {
            if (weaponTransform != null)
                Destroy(weaponTransform.gameObject);
        }
    }
}