using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ResearcherSetupController : MonoBehaviour
{
    [SerializeField] private TMP_InputField participantIdInput;
    [SerializeField] private TMP_Text statusText;

    public void StartStudy()
    {
        string input = participantIdInput.text.Trim();

        if (!int.TryParse(input, out int participantNumber)
            || participantNumber < 1)
        {
            statusText.text =
                "Enter a valid positive participant number.";
            return;
        }

        if (StudyManager.Instance == null)
        {
            statusText.text =
                "StudyManager could not be found.";
            return;
        }

        StudyManager.Instance.StartStudyForParticipant(
            participantNumber);
    }
}
