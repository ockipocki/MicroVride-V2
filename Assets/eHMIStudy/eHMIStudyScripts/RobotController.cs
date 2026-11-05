using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RobotController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float turnSpeed = 90f;

    [Header("Drive State")]
    [SerializeField] private bool isMoving = false;

    private Rigidbody rb;

    private float throttleInput;
    private float steeringInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // Preserve vertical velocity (gravity).
        Vector3 velocity = rb.velocity;

        if (isMoving)
        {
            // Move forward relative to robot orientation.
            Vector3 forwardVelocity = transform.forward
                                     * (throttleInput * moveSpeed);

            rb.velocity = new Vector3(
                forwardVelocity.x,
                velocity.y,
                forwardVelocity.z
            );

            // Rotate around the vertical axis.
            float rotation = steeringInput * turnSpeed * Time.fixedDeltaTime;

            Quaternion turn = Quaternion.Euler(0f, rotation, 0f);

            rb.MoveRotation(rb.rotation * turn);
        }
        else
        {
            // Stop horizontal movement while preserving gravity.
            rb.velocity = new Vector3(0f, velocity.y, 0f);
        }
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    public void StopMoving()
    {
        isMoving = false;
        throttleInput = 0f;
        steeringInput = 0f;
    }

    public void SetDriveInput(float throttle, float steering)
    {
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
        steeringInput = Mathf.Clamp(steering, -1f, 1f);
    }

    // Convenient method for autonomous forward movement.
    public void DriveForward()
    {
        throttleInput = 1f;
        steeringInput = 0f;
        isMoving = true;
    }
}

