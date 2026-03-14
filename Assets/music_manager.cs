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
    }

    public void ButtonSound()
    {
        audioSource.clip = soundEffects[0];
        audioSource.Play();
       // audioSource.PlayOneShot(soundEffects[0]);
    }

    bool BGsoundflag = true;
    bool SoundEffectsflag = true;

    public void ToggleBackgroundSound()
    {
        BGsoundflag = !BGsoundflag;

        menumanager.instance.gameObject.GetComponent<AudioSource>().enabled = BGsoundflag;
    }

    public void ToggleSoundEffects()
    {
        SoundEffectsflag = !SoundEffectsflag;

        GetComponent<AudioSource>().enabled = SoundEffectsflag;
    }
}
