using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ParticipantIDInput : MonoBehaviour
{
    [SerializeField] private TMP_Text displayText;

    private string participantID = "";
    private const int maxLength = 4;

    void Start()
    {
        UpdateDisplay();
    }

    public void AddDigit(string digit)
    {
        if (participantID.Length >= maxLength)
            return;

        participantID += digit;
        UpdateDisplay();
    }

    public void Backspace()
    {
        if (participantID.Length == 0)
            return;

        participantID = participantID.Substring(
            0, participantID.Length - 1);

        UpdateDisplay();
    }

    public void Clear()
    {
        participantID = "";
        UpdateDisplay();
    }

    public void Confirm()
    {
        if (participantID.Length == 0)
        {
            Debug.LogWarning("Enter a participant ID first.");
            return;
        }

        Debug.Log("Participant ID: " + participantID);

        StudyManager.Instance.StartStudyForParticipant(int.Parse(participantID));
    }

    private void UpdateDisplay()
    {
        displayText.text = participantID.Length == 0
            ? "Enter Participant ID"
            : participantID;
    }
}


