using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnePlayerPanel_manager : MonoBehaviour
{

    [SerializeField] GameObject[] BackgroundTheme_btns;

    private void OnEnable()
    {
        if (!PlayerPrefs.HasKey("ThemeSelected"))
        {
            PlayerPrefs.SetInt("ThemeSelected", 0);
        }

        else
        {
            int level = PlayerPrefs.GetInt("ThemeSelected");
        }

        foreach (GameObject go in BackgroundTheme_btns)
        {
            go.transform.GetChild(0).gameObject.SetActive(false);
        }


       
        BackgroundTheme_btns[0].gameObject.transform.GetChild(0).gameObject.SetActive(true);


        PlayerPrefs.SetInt("ThemeSelected", 0);

    }
}
