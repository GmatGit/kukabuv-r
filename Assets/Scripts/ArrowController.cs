using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    public Transform target; // The initial target to look at
    public Transform Parent; // The parent object containing potential targets
    public Vector3 rotationOffset; // Rotation offset to correct the arrow's direction

    void Update()
    {
        // Check if the target is null or destroyed
        if (target == null)
        {
            // Find a new target from the children of the szemétParent
            target = GetNextTarget();

            // If no more targets are available, deactivate the arrow
            if (target == null)
            {
                gameObject.SetActive(false);
                return;
            }
        }

        // Get the direction to the target
        Vector3 direction = target.position - transform.position;

        // Lock the Z and X axes by setting them to zero
        direction.y = 0;

        // Check if the direction is not zero to avoid errors
        if (direction != Vector3.zero)
        {
            // Create a new target position with the same Y value as the arrow
            Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, target.position.z);

            // Rotate the arrow to look at the target position
            transform.LookAt(targetPosition);

            // Apply the rotation offset
            transform.Rotate(rotationOffset);
        }
    }

    // Method to find the next available target
    private Transform GetNextTarget()
    {
        if (Parent != null)
        {
            foreach (Transform child in Parent)
            {
                if (child != null)
                {
                    return child;
                }
            }
        }
        return null;
    }
}
