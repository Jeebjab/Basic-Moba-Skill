using UnityEngine;
using System.Collections.Generic;

public class NoxGasTrap : MonoBehaviour
{
    public float radius = 5f;
    public float damagePerSecond = 5f;
    public float slowMultiplier = 0.5f;

    private List<EntityStats> playersInGas = new List<EntityStats>();
    private bool enemyIsInside = false; 
    void Update()
    {
        Collider[] objectsInRange = Physics.OverlapSphere(transform.position, radius);
        playersInGas.Clear();
        enemyIsInside = false; // Reset every frame

        foreach (Collider col in objectsInRange)
        {
            //ENEMY LOGIC
            if (col.CompareTag("Enemy"))
            {
                enemyIsInside = true; 

                EntityStats eStats = col.GetComponent<EntityStats>();
                if (eStats != null) eStats.TakeGasDamage(damagePerSecond * Time.deltaTime);

                EnemyMovement eMove = col.GetComponent<EnemyMovement>();
                if (eMove != null) eMove.speedMultiplier = slowMultiplier;
            }

            // PLAYER LOGIC
            if (col.CompareTag("Player"))
            {
                EntityStats pStats = col.GetComponent<EntityStats>();
                if (pStats != null)
                {
                    playersInGas.Add(pStats);
                    pStats.health = Mathf.MoveTowards(pStats.health, 150f, 15f * Time.deltaTime);
                    pStats.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
                }
            }
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            EntityStats pStats = playerObj.GetComponent<EntityStats>();
            PlayerMovement pMove = playerObj.GetComponent<PlayerMovement>();

            if (!playersInGas.Contains(pStats))
            {
                if (pMove != null) pMove.speedMultiplier = 1f;
                if (pStats.health > 100f)
                {
                    pStats.health = Mathf.MoveTowards(pStats.health, 100f, 10f * Time.deltaTime);
                    pStats.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }

    // GIZMO LOGIC
    void OnDrawGizmos()
    {
        // Change color based on enemy presence
        if (enemyIsInside)
            Gizmos.color = Color.red;
        else
            Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(transform.position, radius);
    }
}