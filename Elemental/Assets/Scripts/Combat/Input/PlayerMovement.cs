using UnityEngine;
using UnityEngine.InputSystem;

// Movement_Prompt module: input -> 8-direction movement -> dodge roll with stamina cost.
// No combat logic lives here; the combat side may only read IsDodging / OnDodgeStateChanged.
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Dodge roll")]
    [SerializeField] private Key rollKey = Key.Space;
    [SerializeField] private float rollCost = 25f;
    [SerializeField] private float rollDuration = 0.5f;
    [SerializeField] private float rollSpeed = 10f;

    // Vulnerable phase is whatever remains: two independent percentages could sum to
    // more than the roll and silently lie about i-frame coverage.
    [Range(0f, 1f)]
    [SerializeField] private float iFramePhase = 0.6f;

    [Tooltip("Layers physically ignored during the i-frame phase (bullets, enemies, hazards). Must exist in Project Settings.")]
    [SerializeField] private LayerMask rollIgnoredLayers = 0;

    private Rigidbody2D rb;
    private StaminaSystem staminaSystem;
    // Optional combatant gate: a combatant-less movement object must keep working.
    private Combatant combatant;

    private Vector2 moveInput;
    private bool isRolling;
    private float rollTimer;
    private Vector2 rollDirection;
    private bool invulnerablePhaseActive;

    public bool IsDodging => isRolling;

    // Locked roll direction (set at StartRoll). Consumers like the dodge attack must
    // read this instead of recomputing the direction (Weapon_Animation_Prompt sec. 8).
    public Vector2 RollDirection => rollDirection;

    public event System.Action<bool> OnDodgeStateChanged;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        staminaSystem = GetComponent<StaminaSystem>();
        combatant = GetComponent<Combatant>();

        if (rb == null)
            Debug.LogError($"{name}: PlayerMovement requires a Rigidbody2D on the same GameObject.", this);
        if (staminaSystem == null)
            Debug.LogError($"{name}: no StaminaSystem on this GameObject - dodge roll will never start.", this);
    }

    private void OnDisable()
    {
        // A disabled mid-roll object must not leak global layer-ignores.
        EndRoll();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        ReadMovementInput();
        TryStartRoll();
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        if (isRolling)
        {
            AdvanceRoll();
            return;
        }

        // Direct velocity assignment = no inertia (Movement_Prompt sec. 5).
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void ReadMovementInput()
    {
        if (IsMovementBlocked())
        {
            moveInput = Vector2.zero;
            return;
        }

        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput.x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f)
                    + (keyboard.rightArrowKey.isPressed ? 1f : 0f) - (keyboard.leftArrowKey.isPressed ? 1f : 0f);
        moveInput.y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f)
                    + (keyboard.upArrowKey.isPressed ? 1f : 0f) - (keyboard.downArrowKey.isPressed ? 1f : 0f);

        // Normalized diagonals, otherwise 8-direction movement is faster on diagonals.
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    private void TryStartRoll()
    {
        if (isRolling || moveInput.sqrMagnitude <= 0f || IsMovementBlocked())
            return;

        var keyboard = Keyboard.current;
        if (keyboard == null || !keyboard[rollKey].wasPressedThisFrame)
            return;

        if (staminaSystem == null || !staminaSystem.TryConsumeStamina(rollCost))
            return;

        StartRoll();
    }

    private void StartRoll()
    {
        isRolling = true;
        rollTimer = 0f;
        // Direction locks at launch; later input must not steer the roll.
        rollDirection = moveInput.normalized;
        ApplyInvulnerability(true);
        OnDodgeStateChanged?.Invoke(true);
    }

    private void AdvanceRoll()
    {
        rollTimer += Time.fixedDeltaTime;

        if (rollTimer >= rollDuration * iFramePhase && !invulnerablePhaseActive)
            ApplyInvulnerability(false);

        if (rollTimer >= rollDuration)
        {
            EndRoll();
            return;
        }

        rb.linearVelocity = rollDirection * rollSpeed;
    }

    private void EndRoll()
    {
        ApplyInvulnerability(false);
        if (!isRolling)
            return;

        isRolling = false;
        OnDodgeStateChanged?.Invoke(false);
    }

    private void ApplyInvulnerability(bool ignore)
    {
        if (invulnerablePhaseActive == ignore)
            return;

        invulnerablePhaseActive = ignore;

        int playerLayer = gameObject.layer;
        int mask = rollIgnoredLayers.value;
        for (int layer = 0; mask != 0; layer++, mask >>= 1)
        {
            if ((mask & 1) != 0)
                Physics2D.IgnoreLayerCollision(playerLayer, layer, ignore);
        }
    }

    private bool IsMovementBlocked()
    {
        // Spec sec. 30 gate kept (user decision 2026-12-02): freeze stops movement and
        // cancels the roll. This asks "is any action allowed", no combat rules here.
        return combatant != null && !combatant.CanPerformAction();
    }
}
