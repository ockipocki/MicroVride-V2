using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RobotController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float acceleration = 0.8f;
    [SerializeField] private float deceleration = 1.5f;
    [SerializeField] private float turnSpeed = 60f;

    [Header("Turning")]
    [SerializeField] private float turnSpeedReduction = 0.35f;

    [Header("Drive State")]
    [SerializeField] private bool isMoving = false;

    private Rigidbody rb;

    private float throttleInput;
    private float steeringInput;
    private float currentSpeed;

    private NarrowPath currentNarrowPath;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        // Determine desired speed.
        float targetSpeed = isMoving
            ? throttleInput * moveSpeed
            : 0f;

        // Slow down slightly when turning.
        float turningFactor = 1f -
            Mathf.Abs(steeringInput) * turnSpeedReduction;

        targetSpeed *= turningFactor;

        // Choose acceleration or deceleration.
        bool changingDirection =
            currentSpeed * targetSpeed < 0f;

        float rate;

        if (changingDirection ||
            Mathf.Abs(targetSpeed) < Mathf.Abs(currentSpeed))
        {
            rate = deceleration;
        }
        else
        {
            rate = acceleration;
        }

        // Gradually approach target speed.
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            rate * Time.fixedDeltaTime
        );

        // Preserve vertical velocity (gravity).
        Vector3 velocity = rb.velocity;

        Vector3 horizontalVelocity =
            transform.forward * currentSpeed;

        rb.velocity = new Vector3(
            horizontalVelocity.x,
            velocity.y,
            horizontalVelocity.z
        );

        // Smoothly rotate the robot.
        if (isMoving)
        {
            float rotation = steeringInput *
                             turnSpeed *
                             Time.fixedDeltaTime;

            Quaternion turn = Quaternion.Euler(
                0f, rotation, 0f
            );

            rb.MoveRotation(rb.rotation * turn);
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

    public void DriveForward()
    {
        throttleInput = 1f;
        steeringInput = 0f;
        isMoving = true;
    }

    // --- Narrow Path Logic
    // Entering and exiting narrow paths updates currentNarrowPath.
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out NarrowPath narrowPath))
        {
            currentNarrowPath = narrowPath;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out NarrowPath narrowPath)
            && narrowPath == currentNarrowPath)
        {
            currentNarrowPath = null;
        }
    }
}



