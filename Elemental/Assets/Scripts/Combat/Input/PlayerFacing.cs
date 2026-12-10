using UnityEngine;
using UnityEngine.InputSystem;

// Player Facing Prompt: the single source of the player's facing direction.
// Other systems read FacingDirection; they must never compute mouse-to-world themselves.
public class PlayerFacing : MonoBehaviour
{
    [Header("Player Facing")]
    [Tooltip("Camera used for the screen-to-world conversion. Falls back to Camera.main once at startup if not assigned.")]
    [SerializeField] private Camera worldCamera;

    [Tooltip("Below this squared distance the direction is undefined; the last valid facing is kept (Prompt sec. 4).")]
    [SerializeField] private float minimumDirectionThreshold = 0.01f;

    // Source of truth: a unit Vector2 (Prompt sec. 11 - no separate angle state).
    public Vector2 FacingDirection { get; private set; }
    public Vector2 MouseWorldPosition { get; private set; }

    private Camera cachedCamera;

    private void Awake()
    {
        cachedCamera = worldCamera != null ? worldCamera : Camera.main;
        if (cachedCamera == null)
            Debug.LogError($"{name}: no world camera assigned and Camera.main is null - facing cannot be computed.", this);
    }

    private void Update()
    {
        if (cachedCamera == null)
            return;

        var mouse = Mouse.current;
        if (mouse == null)
            return;

        Vector3 mouseScreenPosition = mouse.position.ReadValue();
        Vector3 mouseWorldPosition = cachedCamera.ScreenToWorldPoint(mouseScreenPosition);
        MouseWorldPosition = mouseWorldPosition;

        Vector2 direction = mouseWorldPosition - transform.position;

        // Cursor on the player: direction undefined, keep the last valid facing (Prompt sec. 4).
        if (direction.sqrMagnitude < minimumDirectionThreshold)
            return;

        FacingDirection = direction.normalized;
    }
}