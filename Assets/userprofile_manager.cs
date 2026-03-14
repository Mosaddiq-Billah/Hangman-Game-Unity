using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class userprofile_manager : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI levelNumber;
    [SerializeField] Image fillImage;

    private void OnEnable()
    {
        float levelvalue = PlayerPrefs.GetFloat("level");

        levelNumber.text = "Level: " + PlayerPrefs.GetFloat("level").ToString();

        if (levelvalue % 1f == 0.5f)
        {
            fillImage.fillAmount = 0.5f;
        }

        else
        {
            fillImage.fillAmount = 0f;
        }
    }
}
