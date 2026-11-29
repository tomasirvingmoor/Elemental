using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    private PlayerCombatant playerCombatant;
    private Rigidbody2D rb;
    private Vector2 movement;
    
    private void Start()
    {
        playerCombatant = GetComponent<PlayerCombatant>();
        rb = GetComponent<Rigidbody2D>();
    }
    
    private void Update()
    {
        // Get input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        
        // Normalize movement vector to prevent faster diagonal movement
        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }
    }
    
    private void FixedUpdate()
    {
        // Apply movement
        if (rb != null)
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }
}