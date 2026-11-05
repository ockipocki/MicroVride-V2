using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Study;
using TMPro;

public class StudyManager : MonoBehaviour
{
    public static StudyManager Instance { get; private set; }

    private string[] assignedSequence;
    private int currentIndex;

    private readonly string[][] sequences =
        {
            // Sequence 1
            new[]
            {
                "SceneA",
                "SceneB"
            },

            // Sequence 2
            new[]
            {
                "SceneB",
                "SceneA"
            },
        };

    private void Awake()
    {
        if (StudyLogger.Instance == null)
        {
            Debug.LogError("StudyLogger was not found!");
            return;
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartStudyForParticipant(int participantID)
    {
        // Study Manager initiates Study Logger which depends on the participant ID

        StudyLogger.Instance.Initialize(
            participantID.ToString()
        );

        int sequenceIndex = (participantID - 1) % sequences.Length;

        assignedSequence = sequences[sequenceIndex];
        currentIndex = 0;

        LoadCurrentScene();
    }

    private void LoadCurrentScene()
    {
        string sceneName = assignedSequence[currentIndex];

        Debug.Log($"Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);

        Debug.Log(
            $"[StudyManager] Loading scene. " +
            $"Logger ID: {StudyLogger.Instance?.GetInstanceID()}, " +
            $"Participant: {StudyLogger.Instance?.participantId}"
        );
    }

    public void CompleteEncounter()
    {
        if (assignedSequence == null)
        {
            Debug.LogError("No study sequence has been assigned.");
            return;
        }

        currentIndex++;

        if (currentIndex >= assignedSequence.Length)
        {
            Debug.Log("Test sequence complete!");
            return;
        }

        LoadCurrentScene();
    }
}