using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Stats_manager : MonoBehaviour
{

    [Header("Player Stats")]
    [SerializeField] TextMeshProUGUI CorrectGuesses;
    [SerializeField] TextMeshProUGUI InCorrectGuesses;
    [SerializeField] TextMeshProUGUI Perfect;
    [SerializeField] TextMeshProUGUI TotalRounds;

    private void OnEnable()
    {
        CorrectGuesses.text = PlayerPrefs.GetInt("CorrectGuesses").ToString();
        InCorrectGuesses.text = PlayerPrefs.GetInt("Incorrect").ToString();
        Perfect.text = PlayerPrefs.GetInt("Perfect").ToString();
        TotalRounds.text = PlayerPrefs.GetInt("TotalRounds").ToString();
    }
}
