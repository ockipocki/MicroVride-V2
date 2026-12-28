using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterCompletionController : MonoBehaviour
{
    [Header("Completion Screen")]
    [SerializeField] private GameObject completionScreen;

    private bool isCompleting = false;
    private bool continueClicked = false;

    public void FinishEncounter()
    {
        if (isCompleting) return;

        isCompleting = true;

        StartCoroutine(CompleteEncounterRoutine());
    }

    private IEnumerator CompleteEncounterRoutine()
    {
        // Reset button state
        continueClicked = false;

        // Freeze the simulation
        Time.timeScale = 0f;

        // Display completion screen
        completionScreen.SetActive(true);

        // Wait until the button is clicked
        yield return new WaitUntil(() => continueClicked);

        // Resume time
        Time.timeScale = 1f;

        // Load the next encounter
        StudyManager.Instance.CompleteEncounter();
    }

    public void OnContinueClicked()
    {
        continueClicked = true;
    }
}

