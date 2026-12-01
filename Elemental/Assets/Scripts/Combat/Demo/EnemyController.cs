// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public EnemyCombatant enemyCombatant;
    
    private Transform player;
    private Rigidbody2D rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCombatant = GetComponent<EnemyCombatant>();
        
        // Find the player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }
    
    void Update()
    {
        if (player != null)
        {
            // Move towards the player
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Apply a random element on contact
        if (collision.gameObject.CompareTag("Player"))
        {
            Element randomElement = (Element)Random.Range(0, System.Enum.GetValues(typeof(Element)).Length);
            enemyCombatant.auraController.ApplyAura(randomElement, 5f);
        }
    }
}