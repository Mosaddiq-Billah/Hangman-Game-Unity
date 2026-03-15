using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class onEnable_pencil : MonoBehaviour
{
    private void OnEnable()
    {
        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            GetComponent<AudioSource>().Play();
        }
    }
}
