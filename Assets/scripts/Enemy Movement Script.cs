using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 5f;
    public float speedMultiplier = 1f;
    public float rotationSpeed = 720f;

    void Update()
    {
        float x = 0; float z = 0;
        if (Input.GetKey(KeyCode.UpArrow)) z = 1;
        if (Input.GetKey(KeyCode.DownArrow)) z = -1;
        if (Input.GetKey(KeyCode.LeftArrow)) x = -1;
        if (Input.GetKey(KeyCode.RightArrow)) x = 1;

        Vector3 moveDirection = new Vector3(x, 0, z).normalized;

        if (moveDirection.magnitude >= 0.1f)
        {
            float finalSpeed = speed * speedMultiplier;
            controller.Move(moveDirection * finalSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        speedMultiplier = 1f;
    }
}