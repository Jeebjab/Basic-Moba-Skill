using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAbility : MonoBehaviour
{
    public GameObject gasTrapPrefab;
    public Transform dropPoint;
    public float throwForce = 15f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnTrap();
        }
    }

    void SpawnTrap()
    {
        GameObject trap = Instantiate(gasTrapPrefab, dropPoint.position, dropPoint.rotation);

        Rigidbody rb = trap.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(dropPoint.forward * throwForce, ForceMode.Impulse);
        }
    }
}