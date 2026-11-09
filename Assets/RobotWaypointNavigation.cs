using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RobotWaypointNavigation : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float waypointThreshold = 0.2f;

    private Rigidbody rb;
    private int currentWaypoint = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypoint];

        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        // Check if waypoint has been reached
        if (direction.magnitude < waypointThreshold)
        {
            currentWaypoint++;

            // Stop after the final waypoint
            if (currentWaypoint >= waypoints.Length)
            {
                enabled = false;
                return;
            }

            target = waypoints[currentWaypoint];
            direction = target.position - rb.position;
            direction.y = 0f;
        }

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        // Rotate towards target
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            turnSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);

        // Move forward
        rb.MovePosition(
            rb.position +
            transform.forward * moveSpeed * Time.fixedDeltaTime
        );
    }
}

