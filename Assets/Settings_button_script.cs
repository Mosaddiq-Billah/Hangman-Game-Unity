using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings_button_script : MonoBehaviour
{
    public GameObject BGSoundButton_GameObject;
    public GameObject Sound_EffectButton_GameObject;
    private void OnEnable()
    {
        if (PlayerPrefs.GetInt("soundEffects") == 0)
        {
            Sound_EffectButton_GameObject.GetComponent<Button>().image.sprite = menumanager.instance.crossimg;
        }

        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            Sound_EffectButton_GameObject.GetComponent<Button>().image.sprite = menumanager.instance.tickimg;
        }

        //BG Music
        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
            BGSoundButton_GameObject.GetComponent<Button>().image.sprite = menumanager.instance.tickimg;
        }

        if (PlayerPrefs.GetInt("BGMusic") == 0)
        {
            BGSoundButton_GameObject.GetComponent<Button>().image.sprite = menumanager.instance.crossimg;
        }
    }
}
