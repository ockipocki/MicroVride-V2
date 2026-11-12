using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterCompletionController : MonoBehaviour
{
    [Header("Completion Screen")]
    [SerializeField] private GameObject completionScreen;

    [Header("Settings")]
    [SerializeField] private float delay = 5f;

    private bool isCompleting = false;

    public void FinishEncounter()
    {
        if (isCompleting) return;

        isCompleting = true;

        StartCoroutine(CompleteEncounterRoutine());
    }

    private IEnumerator CompleteEncounterRoutine()
    {
        // Freeze the simulation
        Time.timeScale = 0f;

        // Display completion screen
        completionScreen.SetActive(true);

        // Wait for 5 real-world seconds
        yield return new WaitForSecondsRealtime(delay);

        // Resume time
        Time.timeScale = 1f;

        // Load the next encounter
        StudyManager.Instance.CompleteEncounter();
    }
}

