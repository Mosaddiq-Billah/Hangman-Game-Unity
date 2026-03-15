using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class music_manager : MonoBehaviour
{
    //public static music_manager instance;

    public AudioClip[] soundEffects;
    AudioSource audioSource;

    //private void Awake()
    //{
    //    instance = this;
    //}

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if(!PlayerPrefs.HasKey("BGMusic")
            || !PlayerPrefs.HasKey("soundEffects"))
        {
            PlayerPrefs.SetInt("BGMusic", 1);
            PlayerPrefs.SetInt("soundEffects", 1);
        }

        else
        {
            PlayerPrefs.GetInt("BGMusic");
            PlayerPrefs.GetInt("soundEffects");

        }

        if (PlayerPrefs.GetInt("soundEffects") == 0)
        {
            this.gameObject.GetComponent<AudioSource>().enabled = false;
            SoundEffectsflag = false;
            menumanager.instance.isTick2 = false;
        }

        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            this.gameObject.GetComponent<AudioSource>().enabled = true;
            SoundEffectsflag = true;
            menumanager.instance.isTick2 = true;
        }

        //For background Music
        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
            BGsoundflag = true;
            menumanager.instance.isTick = true;
        }

        if (PlayerPrefs.GetInt("BGMusic") == 0)
        {
            BGsoundflag = false;
            menumanager.instance.isTick = false;
        }
    }

    public void ButtonSound()
    {
        audioSource.clip = soundEffects[0];

        if (audioSource.enabled)
        {
            audioSource.Play();
        }
        
       // audioSource.PlayOneShot(soundEffects[0]);
    }

    static bool BGsoundflag;
    static bool SoundEffectsflag;

    public void ToggleBackgroundSound()
    {
        BGsoundflag = !BGsoundflag;

        menumanager.instance.gameObject.GetComponent<AudioSource>().enabled = BGsoundflag;

        if (BGsoundflag)
        {
            PlayerPrefs.SetInt("BGMusic",1);
            menumanager.instance.gameObject.GetComponent<AudioSource>().Play();
        }

        // if (!BGsoundflag)
        else
        {
            PlayerPrefs.SetInt("BGMusic", 0);
        }

      //  PlayerPrefs.SetInt("BGMusic", BGsoundflag ? 1 : 0);
        

    }

    public void ToggleSoundEffects()
    {
        SoundEffectsflag = !SoundEffectsflag;

        GetComponent<AudioSource>().enabled = SoundEffectsflag;

        

        PlayerPrefs.SetInt("soundEffects", SoundEffectsflag ? 1 : 0);
    }
}
