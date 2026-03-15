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

        if(!PlayerPrefs.HasKey("BGmusic")
            || !PlayerPrefs.HasKey("soundEffects"))
        {
            PlayerPrefs.SetInt("BGMusic", 0);
            PlayerPrefs.SetInt("soundEffects", 0);
        }

        else
        {
            PlayerPrefs.GetInt("BGMusic", 0);
            PlayerPrefs.GetInt("soundEffects", 0);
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

    bool BGsoundflag = true;
    bool SoundEffectsflag = true;

    public void ToggleBackgroundSound()
    {
        BGsoundflag = !BGsoundflag;

        menumanager.instance.gameObject.GetComponent<AudioSource>().enabled = BGsoundflag;

        PlayerPrefs.SetInt("BGMusic", BGsoundflag ? 1 : 0);
        

    }

    public void ToggleSoundEffects()
    {
        SoundEffectsflag = !SoundEffectsflag;

        GetComponent<AudioSource>().enabled = SoundEffectsflag;

        PlayerPrefs.SetInt("soundEffects", SoundEffectsflag ? 1 : 0);
    }
}
