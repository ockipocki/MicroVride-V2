using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedestrianMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform destination;
    [SerializeField] private float moveSpeed = 1.4f;
    [SerializeField] private float turnSpeed = 5f;
    [SerializeField] private float stoppingDistance = 0.1f;

    private void Update()
    {
        if (destination == null)
            return;

        // Keep the pedestrian at its current height
        Vector3 target = destination.position;
        target.y = transform.position.y;

        Vector3 direction = target - transform.position;

        // Stop when reaching the destination
        if (direction.magnitude <= stoppingDistance)
            return;

        // Rotate smoothly toward the destination
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        // Move toward the destination
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }
}

