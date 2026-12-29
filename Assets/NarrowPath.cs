using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//public class NarrowPath : MonoBehaviour
//{
//    // Assign the reverse point associated to this NarrowPath collider
//    [SerializeField] private Transform reverseWaypoint;

//    public Transform ReverseWaypoint => reverseWaypoint;
//}

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public sealed class NarrowPath : MonoBehaviour
{
    [SerializeField] Transform reverseWaypoint;

    public Transform ReverseWaypoint
    {
        get
        {
            if (reverseWaypoint) return reverseWaypoint;
            if (transform.childCount == 1) return transform.GetChild(0);
            foreach (Transform child in transform)
                if (string.Equals(child.name, "ReverseWaypoint",
                    System.StringComparison.OrdinalIgnoreCase)) return child;
            return null;
        }
    }

    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public bool Occupied(LayerMask players)
    {
        BoxCollider box = GetComponent<BoxCollider>();
        Vector3 s = transform.lossyScale;
        Vector3 half = Vector3.Scale(box.size,
            new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z))) * .5f;
        return Physics.CheckBox(transform.TransformPoint(box.center), half,
            transform.rotation, players, QueryTriggerInteraction.Collide);
    }

    void OnDrawGizmosSelected()
    {
        Transform p = ReverseWaypoint;
        if (!p) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, p.position);
        Gizmos.DrawWireSphere(p.position, .12f);
    }
}

