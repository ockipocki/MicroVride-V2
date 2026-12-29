using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Planar, differential-drive style motion. The body origin is the axle midpoint.
// Use dedicated layers for players, narrow triggers and solid obstacles.
[DisallowMultipleComponent, RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class DeliveryRobotDriver : MonoBehaviour
{
    public enum Mode
    {
        Driving, Yielding, BrakingToReverse, Paused, Reversing,
        WaitingForPass, Finished, Fault
    }
    [Header("Route in traversal order")]
    [SerializeField] Transform[] waypoints;
    [SerializeField, Min(.02f)] float waypointRadius = .2f;
    [SerializeField, Min(.005f)] float stopTolerance = .035f;
    [Header("Motion (metres, seconds, degrees)")]
    [SerializeField, Min(.05f)] float forwardSpeed = 1.5f;
    [SerializeField, Min(.05f)] float reverseSpeed = .6f;
    [SerializeField, Min(.05f)] float acceleration = .8f;
    [SerializeField, Min(.05f)] float deceleration = 1.5f;
    [SerializeField, Min(1)] float turnSpeed = 75f;
    [SerializeField, Min(1)] float turnAcceleration = 180f;
    [Header("Detection")]
    [SerializeField] LayerMask players;
    [SerializeField] LayerMask narrowPaths;
    [Tooltip("Walls, props and other solid obstructions. Exclude ground and self.")]
    [SerializeField] LayerMask obstacles;
    [SerializeField, Min(.1f)] float yieldDistance = 3f;
    [SerializeField, Min(0)] float sideMargin = .25f;
    [SerializeField, Min(0)] float clearDelay = .6f;
    [SerializeField, Min(0)] float pauseBeforeReverse = 2f;
    [Header("Live telemetry")]
    [SerializeField] Mode mode;
    [SerializeField] int index;
    [SerializeField] float speed;
    [SerializeField] float yawRate;
    public Mode State => mode;
    public float SignedSpeed => speed;
    public int TargetIndex => index;

    Rigidbody body;
    BoxCollider hull;
    NarrowPath retreatPath;
    readonly Collider[] zones = new Collider[8];
    Vector3 stoppedAt;
    float timer;
    bool rearHold;
    Vector3 half, offset;
    Vector3 Forward => body.rotation * Vector3.forward;
    Vector3 Centre => body.position + body.rotation * offset;

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        hull = GetComponent<BoxCollider>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        Vector3 scale = transform.lossyScale;
        half = Vector3.Scale(hull.size, scale) * .5f;
        offset = Vector3.Scale(hull.center, scale);
        int self = 1 << gameObject.layer;
        if (!hull.enabled || hull.isTrigger || Mathf.Min(half.x, half.y, half.z) <= 0 ||
            Vector3.Dot(transform.up, Vector3.up) < .9999f ||
            players.value == 0 || narrowPaths.value == 0 ||
            ((players.value | obstacles.value | narrowPaths.value) & self) != 0 ||
            (players.value & narrowPaths.value) != 0)
        { Fail("Check layers, upright rotation, positive scale and solid root BoxCollider."); return; }
        if (waypoints == null || waypoints.Length == 0)
        { Fail("Assign the route first."); return; }
        foreach (Transform point in waypoints)
            if (!point) { Fail("Empty route slot."); return; }
        if (obstacles.value == 0) Debug.LogWarning("No solid obstacle layers selected.", this);
        index = 0;
        speed = yawRate = 0;
        mode = Mode.Driving;
    }

    void Fail(string reason)
    {
        mode = Mode.Fault;
        speed = yawRate = 0;
        Debug.LogError(name + " stopped. " + reason, this);
    }

    // Test the actual hull against trigger volumes, including when spawned inside.
    NarrowPath CurrentPath()
    {
        int count = Physics.OverlapBoxNonAlloc(Centre, half, zones, body.rotation,
            narrowPaths, QueryTriggerInteraction.Collide);
        if (count == 0) return null;
        NarrowPath p = zones[0].GetComponent<NarrowPath>();
        if (count != 1 || !p || !zones[0].isTrigger || !(zones[0] is BoxCollider))
        { Fail("Use one non-overlapping NarrowPath trigger per passage."); return null; }
        return p;
    }

    bool PlayerInLane(bool reverse, float range)
    {
        Vector3 extent = new Vector3(half.x + sideMargin, half.y, range * .5f);
        Vector3 centre = Centre + Forward * ((reverse ? -1 : 1) * (half.z + extent.z));
        return Physics.CheckBox(centre, extent, body.rotation, players,
                                QueryTriggerInteraction.Collide);
    }

    float BrakeRange(float dt) => speed * speed / (2 * deceleration) + Mathf.Abs(speed) * dt;

    void FixedUpdate()
    {
        if (mode == Mode.Finished || mode == Mode.Fault) return;
        float dt = Time.fixedDeltaTime;
        float range = Mathf.Max(yieldDistance, BrakeRange(dt) + .2f);

        if (mode == Mode.Driving || mode == Mode.Yielding)
        {
            if (PlayerInLane(false, range))
            {
                timer = 0;
                retreatPath = CurrentPath();
                if (mode == Mode.Fault) return;
                mode = retreatPath ? Mode.BrakingToReverse : Mode.Yielding;
            }
            else if (mode == Mode.Yielding && ClearForDelay(dt))
                mode = Mode.Driving;
        }

        switch (mode)
        {
            case Mode.Driving:
                while (index < waypoints.Length - 1 && waypoints[index] &&
                       Flat(waypoints[index].position - body.position).sqrMagnitude <= waypointRadius * waypointRadius)
                    index++;
                Drive(waypoints[index], false, dt);
                break;
            case Mode.Yielding:
                Brake(dt);
                break;
            case Mode.BrakingToReverse:
                Brake(dt);
                if (Stopped)
                {
                    if (!retreatPath || !retreatPath.ReverseWaypoint ||
                        Vector3.Dot(Flat(retreatPath.ReverseWaypoint.position - body.position), Forward) >= 0)
                    { Fail("Place the narrow path's reverse waypoint behind the robot."); return; }
                    stoppedAt = body.position;
                    mode = Mode.Paused;
                    timer = 0;
                }
                break;
            case Mode.Paused:
                timer += dt;
                if (timer + .00001f >= pauseBeforeReverse)
                { mode = Mode.Reversing; timer = 0; rearHold = false; }
                break;
            case Mode.Reversing:
                if (!retreatPath) { Fail("Lost narrow path."); return; }
                if (PlayerInLane(true, range)) { rearHold = true; timer = 0; }
                else if (rearHold && ClearForDelay(dt)) rearHold = false;
                if (rearHold) Brake(dt);
                else Drive(retreatPath.ReverseWaypoint, true, dt);
                break;
            case Mode.WaitingForPass:
                if (!retreatPath) { Fail("Lost narrow path."); return; }
                // Cover the gap between the refuge and the passage too.
                float returnRange = Mathf.Max(range, Flat(stoppedAt - body.position).magnitude);
                if (retreatPath.Occupied(players) || PlayerInLane(false, returnRange)) timer = 0;
                else if (ClearForDelay(dt))
                { retreatPath = null; mode = Mode.Driving; }
                break;
        }
    }

    bool Stopped => speed == 0f && yawRate == 0f;
    bool ClearForDelay(float dt)
    {
        timer += dt;
        if (timer < clearDelay) return false;
        timer = 0;
        return true;
    }

    void Brake(float dt) => Step(0, 0, dt);

    void Drive(Transform target, bool reverse, float dt)
    {
        if (!target) { Fail("Missing destination."); return; }
        Vector3 delta = Flat(target.position - body.position);
        float distance = delta.magnitude;
        bool terminal = reverse || index == waypoints.Length - 1;
        if (terminal && distance <= stopTolerance)
        {
            Brake(dt);
            if (Stopped)
            {
                mode = reverse ? Mode.WaitingForPass : Mode.Finished;
                timer = 0;
            }
            return;
        }

        Vector3 desired = reverse ? -delta : delta;
        float error = Vector3.SignedAngle(Forward, desired, Vector3.up);
        float angle = Mathf.Abs(error);
        float yaw = Mathf.Sign(error) * Mathf.Min(turnSpeed, Mathf.Min(angle * 4f,
            Mathf.Sqrt(2f * turnAcceleration * angle)));
        // Avoid driving sideways. Rotate in place for large heading errors.
        float cruise = reverse ? reverseSpeed : forwardSpeed;
        float cornerSpeed = 0;
        if (!terminal)
        {
            Transform next = waypoints[index + 1];
            if (!next) { Fail("Missing next waypoint."); return; }
            float bend = Vector3.Angle(delta, Flat(next.position - target.position));
            cornerSpeed = cruise * (1f - Mathf.InverseLerp(5, 65, bend));
            // Account for closely spaced points immediately before the final stop.
            if (index + 2 == waypoints.Length)
                cornerSpeed = Mathf.Min(cornerSpeed, Mathf.Sqrt(2f * deceleration *
                    Mathf.Max(0, Flat(next.position - target.position).magnitude - stopTolerance)));
        }
        float remaining = Mathf.Max(0, distance - (terminal ? stopTolerance * .5f : waypointRadius * .5f)
                                    - Mathf.Abs(speed) * dt);
        float limit = Mathf.Sqrt(cornerSpeed * cornerSpeed + 2f * deceleration * remaining);
        float goal = Mathf.Min(cruise, limit) * (1f - Mathf.InverseLerp(3, 42, angle));
        // Brake for fixed obstacles along the intended direction of travel.
        Vector3 travel = reverse ? -Forward : Forward;
        if (obstacles.value != 0 && Physics.BoxCast(Centre, half, travel, out RaycastHit hit,
            body.rotation, BrakeRange(dt) + .12f, obstacles, QueryTriggerInteraction.Ignore))
            goal = Mathf.Min(goal, Mathf.Sqrt(2f * deceleration *
                Mathf.Max(0, hit.distance - .08f - Mathf.Abs(speed) * dt)));
        Step(reverse ? -goal : goal, yaw, dt);
    }

    void Step(float goal, float yaw, float dt)
    {
        float rate = Mathf.Abs(goal) > Mathf.Abs(speed) ? acceleration : deceleration;
        speed = Mathf.MoveTowards(speed, goal, rate * dt);
        yawRate = Mathf.MoveTowards(yawRate, yaw, turnAcceleration * dt);
        Quaternion rotation = Quaternion.AngleAxis(yawRate * dt, Vector3.up) * body.rotation;
        Vector3 direction = Quaternion.AngleAxis(yawRate * dt * .5f, Vector3.up) * Forward;
        Vector3 position = body.position + direction * (speed * dt);
        // Kinematic bodies need an explicit clearance check. Stop before contact.
        Vector3 c = position + rotation * offset;
        if (Physics.CheckBox(c, half, rotation, players, QueryTriggerInteraction.Collide) ||
            Physics.CheckBox(c, half, rotation, obstacles, QueryTriggerInteraction.Ignore))
        { speed = yawRate = 0; return; }
        body.MoveRotation(rotation);
        body.MovePosition(position);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 last = transform.position;
        if (waypoints == null) return;
        foreach (Transform point in waypoints)
        {
            if (!point) continue;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(last, point.position);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(point.position, waypointRadius);
            last = point.position;
        }
        BoxCollider box = GetComponent<BoxCollider>();
        if (!box) return;
        Gizmos.color = Color.magenta;
        Vector3 size = Vector3.Scale(box.size, transform.lossyScale);
        Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(box.center), transform.rotation, Vector3.one);
        float sign = mode == Mode.Reversing ? -1f : 1f;
        Gizmos.DrawWireCube(Vector3.forward * (sign * (size.z + yieldDistance) * .5f),
            new Vector3(size.x + 2 * sideMargin, size.y, yieldDistance));
        Gizmos.matrix = Matrix4x4.identity;
    }
}

