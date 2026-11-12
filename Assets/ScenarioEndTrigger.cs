using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScenarioEndTrigger : MonoBehaviour
{
    [SerializeField] private EncounterCompletionController completionController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            completionController.FinishEncounter();
        }
    }
}
