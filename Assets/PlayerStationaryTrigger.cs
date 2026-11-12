using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStationaryTrigger : MonoBehaviour
{
    [Header("Robot")]
    [SerializeField] private RobotWaypointNavigation robot;

    [Header("Detection")]
    [SerializeField] private float stationaryDuration = 2f;
    [SerializeField] private float movementThreshold = 0.05f;

    private Transform player;
    private Vector3 lastPosition;

    private float stationaryTimer = 0f;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        player = other.transform.root;

        lastPosition = player.position;
        stationaryTimer = 0f;
        triggered = false;
    }

    private void Update()
    {
        if (player == null || triggered)
            return;

        // Calculate horizontal movement speed
        Vector3 movement = player.position - lastPosition;
        movement.y = 0f;

        float speed = movement.magnitude / Time.deltaTime;

        lastPosition = player.position;

        // Check if player is standing still
        if (speed < movementThreshold)
        {
            stationaryTimer += Time.deltaTime;
        }
        else
        {
            stationaryTimer = 0f;
        }

        // Resume robot after 2 seconds
        if (stationaryTimer >= stationaryDuration)
        {
            triggered = true;
            robot.ResumeNavigation();

            Debug.Log("Player stood still. Robot resuming navigation.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (player == null)
            return;

        if (other.transform.root == player)
        {
            player = null;
            stationaryTimer = 0f;
            triggered = false;
        }
    }
}

