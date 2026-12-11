using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackoutDebugger : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.LogWarning(
            "Blackout activated at time: " + Time.time +
            "\nStack trace:\n" + System.Environment.StackTrace,
            this
        );
    }

    private void OnDisable()
    {
        Debug.Log("Blackout deactivated at time: " + Time.time);
    }
}