using UnityEngine;
using UnityEngine.InputSystem; 

public class CombatTester : MonoBehaviour
{
   
    public EntityStats playerStats;
    public EntityStats enemyStats;

    public float testDamage = 10f;

    void Update()
    {
        if (Keyboard.current == null) return;

        // Press R to damage the Player
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (playerStats != null)
            {
                playerStats.TakeDamage(testDamage);
                Debug.Log("Player damage");
            }
        }

        // Press K to damage the Enemy
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            if (enemyStats != null)
            {
                enemyStats.TakeDamage(testDamage);
                Debug.Log("Enemy damage!");
            }
        }
    }
}