using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinPanel_Script : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI NextRoundBtn_text;
    [SerializeField] Button NextRound_btn;

    private void OnEnable()
    {
        if (GameManager.JourneyMode && !GameManager.CompetitionMode)
        {
            NextRound_btn.onClick.RemoveAllListeners(); // Clear previous actions

            NextRoundBtn_text.text = "New Journey";
            NextRound_btn.onClick.AddListener(GameManager.instance.NextJourneyButton);
        }

        //if (!GameManager.CompetitionMode && !GameManager.JourneyMode)
        else
        {
            NextRound_btn.onClick.RemoveAllListeners(); // Clear previous actions

            NextRoundBtn_text.text = "Next Round";
            NextRound_btn.onClick.AddListener(GameManager.instance.StartNewRound);
        }

        
    }
}
