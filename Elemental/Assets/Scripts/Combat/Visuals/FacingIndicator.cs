using UnityEngine;

// Player Facing Prompt sec. 12: debug/visual representation of the facing
// direction - an optional child object of the Player that rotates toward
// PlayerFacing.FacingDirection. Pure visual: it never writes the direction
// and has no influence on gameplay (sec. 20 criterion 14).
public class FacingIndicator : MonoBehaviour
{
    [Tooltip("Offset of the stick's center along the facing direction.")]
    [SerializeField] private float distanceFromPlayer = 0.75f;

    [Tooltip("Length of the thin stick (along the facing direction).")]
    [SerializeField] private float stickLength = 0.2f;

    [Tooltip("Thickness of the stick (perpendicular to the facing direction).")]
    [SerializeField] private float stickThickness = 0.04f;

    private PlayerFacing facing;
    private SpriteRenderer stickRenderer;

    private void Awake()
    {
        facing = GetComponentInParent<PlayerFacing>();
        if (facing == null)
        {
            Debug.LogError($"{name}: no PlayerFacing found on this object or its parents.", this);
            enabled = false;
            return;
        }

        stickRenderer = GetComponent<SpriteRenderer>();
        ApplyStickSize();
    }

    private void LateUpdate()
    {
        if (facing == null)
            return;

        Vector2 direction = facing.FacingDirection;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localPosition = direction * distanceFromPlayer;
    }

    // The default sprite is a circle the size of the player; reshape it into a
    // thin stick via the renderer bounds instead of importing a new asset.
    private void ApplyStickSize()
    {
        if (stickRenderer == null || stickRenderer.sprite == null)
            return;

        float spriteWidth = stickRenderer.sprite.bounds.size.x;
        float spriteHeight = stickRenderer.sprite.bounds.size.y;
        if (spriteWidth <= 0f || spriteHeight <= 0f)
            return;

        stickRenderer.drawMode = SpriteDrawMode.Sliced;
        stickRenderer.size = new Vector2(stickLength / spriteWidth, stickThickness / spriteHeight);
    }
}