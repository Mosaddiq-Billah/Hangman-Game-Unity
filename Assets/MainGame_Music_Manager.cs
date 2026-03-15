using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainGame_Music_Manager : MonoBehaviour
{
    
    [SerializeField] AudioSource[] audioSource;

    [SerializeField] AudioSource BGSource;

    public void Start()
    {
        //  audioSource = GetComponent<AudioSource>();

        if (PlayerPrefs.GetInt("BGMusic") == 0)
        {
            //GetComponent<AudioSource>().enabled = false;
            //GetComponent<AudioSource>().Stop();
            BGSource.enabled = false;
            BGSource.Stop();
        }

        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
          //  GetComponent<AudioSource>().enabled = true;
            BGSource.enabled = true;
        }

       if (PlayerPrefs.GetInt("soundEffects") == 0)
        {
            foreach (AudioSource source in audioSource)
            {
                source.enabled = false;
                source.Stop();
            }
        }

       else
        {
            foreach (AudioSource source in audioSource)
            {
                source.enabled = true;
            }
        }

    }

    
}
