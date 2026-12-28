using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Study;
using TMPro;

public class StudyManager : MonoBehaviour
{
    [Header("Development Testing")]
    [SerializeField] private bool debugStartInCurrentScene = false;
    [SerializeField] private int debugParticipantID = 1;

    public static StudyManager Instance { get; private set; }

    private string[] assignedSequence;
    private int currentIndex;
    // Balanced Latin Square ordering of encounters to mitigate carryover effect
    //private readonly string[][] sequences =
    //{
    //    // Sequence 1
    //    new[]
    //    {
    //        //"Training",
    //        "SidewalkEncounterOPT",
    //        "TSectionEncounterOPT",
    //        "TurningEncounterOPT",
    //        "NarrowEncounterOPT"
    //    },

    //    // Sequence 2
    //    new[]
    //    {
    //        //"Training",
    //        "TSectionEncounterOPT",
    //        "NarrowEncounterOPT",
    //        "SidewalkEncounterOPT",
    //        "TurningEncounterOPT"
    //    },

    //    // Sequence 3
    //    new[]
    //    {
    //        //"Training",
    //        "NarrowEncounterOPT",
    //        "TurningEncounterOPT",
    //        "TSectionEncounterOPT",
    //        "SidewalkEncounterOPT"
    //    },

    //    // Sequence 4
    //    new[]
    //    {
    //        //"Training",
    //        "TurningEncounterOPT",
    //        "SidewalkEncounterOPT",
    //        "NarrowEncounterOPT",
    //        "TSectionEncounterOPT"
    //    },

    //};
    private readonly string[][] sequences =
    {
        // Sequence 1
        new[]
        {
            "SidewalkEncounterWalk",    "SidewalkEncounterOPT",
            "TSectionEncounterOPT", "TSectionEncounterWalk",
            "TurningEncounterWalk",     "TurningEncounterOPT",
            "NarrowEncounterOPT",   "NarrowEncounterWalk"
        },

        // Sequence 2
        new[]
        {
            "SidewalkEncounterOPT", "SidewalkEncounterWalk",
            "TSectionEncounterWalk",    "TSectionEncounterOPT",
            "TurningEncounterOPT",  "TurningEncounterWalk",
            "NarrowEncounterWalk",      "NarrowEncounterOPT"
        },

        // Sequence 3
        new[]
        {
            "TSectionEncounterWalk",    "TSectionEncounterOPT",
            "NarrowEncounterOPT",   "NarrowEncounterWalk",
            "SidewalkEncounterWalk",    "SidewalkEncounterOPT",
            "TurningEncounterOPT",  "TurningEncounterWalk"
        },

        // Sequence 4
        new[]
        {
            "TSectionEncounterOPT", "TSectionEncounterWalk",
            "NarrowEncounterWalk",      "NarrowEncounterOPT",
            "SidewalkEncounterOPT", "SidewalkEncounterWalk",
            "TurningEncounterWalk",     "TurningEncounterOPT"
        },

        // Sequence 5
        new[]
        {
            "NarrowEncounterWalk",      "NarrowEncounterOPT",
            "TurningEncounterOPT",  "TurningEncounterWalk",
            "TSectionEncounterWalk",    "TSectionEncounterOPT",
            "SidewalkEncounterOPT", "SidewalkEncounterWalk"
        },

        // Sequence 6
        new[]
        {
            "NarrowEncounterOPT",   "NarrowEncounterWalk",
            "TurningEncounterWalk",     "TurningEncounterOPT",
            "TSectionEncounterOPT", "TSectionEncounterWalk",
            "SidewalkEncounterWalk",    "SidewalkEncounterOPT"
        },

        // Sequence 7
        new[]
        {
            "TurningEncounterWalk",     "TurningEncounterOPT",
            "SidewalkEncounterOPT", "SidewalkEncounterWalk",
            "NarrowEncounterWalk",      "NarrowEncounterOPT",
            "TSectionEncounterOPT", "TSectionEncounterWalk"
        },

        // Sequence 8
        new[]
        {
            "TurningEncounterOPT",  "TurningEncounterWalk",
            "SidewalkEncounterWalk",    "SidewalkEncounterOPT",
            "NarrowEncounterOPT",   "NarrowEncounterWalk",
            "TSectionEncounterWalk",    "TSectionEncounterOPT"
        }
};
    private void Start()
    {
        // Only the active StudyManager should initialize
        if (Instance != this)
            return;

        if (debugStartInCurrentScene)
        {
            StartStudyForTesting(debugParticipantID);
        }
    }

    public void StartStudyForTesting(int participantID)
    {
        int sequenceIndex = (participantID - 1) % sequences.Length;

        assignedSequence = sequences[sequenceIndex];

        // Find the currently open scene in the assigned sequence
        currentIndex = System.Array.IndexOf(
            assignedSequence,
            SceneManager.GetActiveScene().name
        );

        if (currentIndex == -1)
        {
            Debug.LogError("Current scene is not in the assigned sequence!");
            return;
        }

        Debug.Log("DEBUG: Starting at " +
                  assignedSequence[currentIndex] +
                  " for participant " + participantID);
    }

    private void Awake()
    {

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
        // Ensure simulation is running when a scene loads
        Time.timeScale = 1f;

        string sceneName = assignedSequence[currentIndex];

        SceneManager.LoadScene(sceneName);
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