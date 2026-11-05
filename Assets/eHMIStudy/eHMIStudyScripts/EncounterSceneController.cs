using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterSceneController : MonoBehaviour
{
    public void NextScene()
    {
        if (StudyManager.Instance != null)
        {
            StudyManager.Instance.CompleteEncounter();
        }
        else
        {
            Debug.LogError("StudyManager not found!");
        }
    }
}
