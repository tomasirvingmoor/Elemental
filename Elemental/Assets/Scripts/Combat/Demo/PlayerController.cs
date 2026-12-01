// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public PlayerCombatant playerCombatant;
    
    private Rigidbody2D rb;
    private Vector2 movement;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCombatant = GetComponent<PlayerCombatant>();
    }
    
    void Update()
    {
        // Handle movement input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        
        // Handle combat input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
        
        // Element selection (1-5 keys)
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ApplyElement(Element.Pyro);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ApplyElement(Element.Hydro);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ApplyElement(Element.Electro);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ApplyElement(Element.Anemo);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ApplyElement(Element.Void);
        }
    }
    
    void FixedUpdate()
    {
        // Move the player
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
    
    void Attack()
    {
        // Find the nearest enemy to attack
        EnemyCombatant enemy = FindObjectOfType<EnemyCombatant>();
        if (enemy != null)
        {
            DamageData attack = new DamageData(Element.Pyro, true, DamageSource.Attack);
            attack.AddScaling(StatType.ATK, 1.0f);
            attack.additionalDamage = 10f;

            DamageRequest request = new DamageRequest(playerCombatant, enemy, attack);
            DamageManager.ProcessDamageRequest(request);
        }
    }
    
    void ApplyElement(Element element)
    {
        // Apply an element aura to the player
        playerCombatant.auraController.ApplyAura(element, 10f);
    }
}