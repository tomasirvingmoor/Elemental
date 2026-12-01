// LEGACY: unused demo/test script from pre-AuraDamageTest scenes — not referenced
// by any scene, prefab, or active code. Do not read unless the user asks.
using UnityEngine;

public class SimpleCombatTest : MonoBehaviour
{
    public PlayerCombatant player;
    public EnemyCombatant enemy;
    
    void Start()
    {
        // Ensure we have references to combatants
        if (player == null)
        {
            player = FindObjectOfType<PlayerCombatant>();
        }
        
        if (enemy == null)
        {
            enemy = FindObjectOfType<EnemyCombatant>();
        }
        
        // Initialize combatants if needed
        if (player != null && enemy != null)
        {
            Debug.Log("Simple Combat Test Started");
            Debug.Log($"Player HP: {player.CurrentHP}/{player.MaxHP}");
            Debug.Log($"Enemy HP: {enemy.CurrentHP}/{enemy.MaxHP}");
        }
    }
    
    void Update()
    {
        // Simple input for testing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TestAttack();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ApplyPyro();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ApplyHydro();
        }
    }
    
    void TestAttack()
    {
        if (player != null && enemy != null)
        {
            DamageData attack = new DamageData(Element.Pyro, true, DamageSource.Attack);
            attack.AddScaling(StatType.ATK, 1.0f);
            attack.additionalDamage = 10f;

            DamageRequest request = new DamageRequest(player, enemy, attack);
            DamageManager.ProcessDamageRequest(request);

            Debug.Log($"Player attacked enemy! Enemy HP: {enemy.CurrentHP}/{enemy.MaxHP}");
        }
    }
    
    void ApplyPyro()
    {
        if (player != null)
        {
            player.auraController.ApplyAura(Element.Pyro, 10f);
            Debug.Log("Applied Pyro element to player");
        }
    }
    
    void ApplyHydro()
    {
        if (player != null)
        {
            player.auraController.ApplyAura(Element.Hydro, 10f);
            Debug.Log("Applied Hydro element to player");
        }
    }
}