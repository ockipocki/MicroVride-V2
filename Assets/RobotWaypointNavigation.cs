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

    [Header("Waypoint Visualization")]
    [SerializeField] private Color waypointColor = Color.green;
    [SerializeField] private Color pathColor = Color.yellow;
    [SerializeField] private float waypointRadius = 0.2f;

    private Rigidbody rb;
    private int currentWaypoint = 0;

    [Header("Waiting")]
    [SerializeField] private bool[] waitAtWaypoint;

    private bool isWaiting = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    /*private void FixedUpdate()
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
    }*/


    private void FixedUpdate()
    {
        // Stay idle until triggered
        if (isWaiting)
            return;

        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypoint];

        if (target == null)
            return;

        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        // Check if waypoint has been reached
        if (direction.magnitude < waypointThreshold)
        {
            // Check whether this waypoint requires waiting
            if (waitAtWaypoint != null &&
                currentWaypoint < waitAtWaypoint.Length &&
                waitAtWaypoint[currentWaypoint])
            {
                isWaiting = true;

                // Stop horizontal movement
                Vector3 velocity = rb.velocity;
                rb.velocity = new Vector3(0f, velocity.y, 0f);

                return;
            }

            currentWaypoint++;

            // Stop after the final waypoint
            if (currentWaypoint >= waypoints.Length)
            {
                enabled = false;
                return;
            }

            target = waypoints[currentWaypoint];

            if (target == null)
                return;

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
    public void ResumeNavigation()
    {
        if (!isWaiting)
            return;

        isWaiting = false;
        currentWaypoint++;

        // Check if the route is finished
        if (currentWaypoint >= waypoints.Length)
        {
            enabled = false;
        }
    }


    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        // Draw waypoint markers
        Gizmos.color = waypointColor;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawSphere(waypoints[i].position, waypointRadius);

            // Draw waypoint numbers
            #if UNITY_EDITOR
                UnityEditor.Handles.Label(
                    waypoints[i].position + Vector3.up * 0.4f,
                    "WP " + i
                );
            #endif
        }

        // Draw connecting lines
        Gizmos.color = pathColor;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] == null || waypoints[i + 1] == null)
                continue;

            Gizmos.DrawLine(
                waypoints[i].position,
                waypoints[i + 1].position
            );
        }
    }
}

