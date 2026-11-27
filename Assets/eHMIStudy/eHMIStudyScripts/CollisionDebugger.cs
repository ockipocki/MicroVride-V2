using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CollisionDebugger : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit: " + collision.collider.name,
                  collision.collider.gameObject);

        foreach (ContactPoint contact in collision.contacts)
        {
            Debug.DrawRay(
                contact.point,
                contact.normal * 2f,
                Color.red,
                30f
            );
        }
    }
}