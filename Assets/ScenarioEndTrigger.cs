using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenarioEndTrigger : MonoBehaviour
{
    //[SerializeField] private string nextSceneName;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        // Check that the object entering is the player
        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            // Make Game Manager load next scene instead
            //SceneManager.LoadScene(nextSceneName);
            StudyManager.Instance.CompleteEncounter();
        }
    }
}

