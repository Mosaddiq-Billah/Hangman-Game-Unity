using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;

public class astronauts_animation : MonoBehaviour
{
    [SerializeField] Animator[] anim;

    [SerializeField] GameObject[] astronautsGameobject;

    public static astronauts_animation instance;


    private void Awake()
    {
        instance= this;
    }

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < anim.Length; i++)
        {
            anim[i].SetBool("start", true);
            anim[i].SetBool("fall", false);
        }

        foreach (GameObject astronauts in astronautsGameobject)
        {
            astronauts.SetActive(true);
        }


        if (gameObject.activeInHierarchy)
        {     
             StartCoroutine(PlaySequence());                       
        }
        
        
        
    }

    System.Collections.IEnumerator PlaySequence()
    {
        // Wait for StateA duration
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < anim.Length; i++)
        {
            anim[i].SetBool("start", false);
        }


            yield return new WaitForSeconds(0.8f);
       // this.gameObject.SetActive(false);
        //GameManager.instance.InitializeButtons();
        GameManager.instance.ShowBeginScreen();
    }


    //For falling animation
    public void StartAnimationAstronaut(int index)
    {
        Debug.Log("index is" + index);

        anim[index].SetBool("fall", true);

        // astronautsGameobject[index].SetActive(false);

        //Works by allowing to make fall everyone

        //Now I have to set the logic that when everyone falls away so the game over must be shown



        //  if(index == 6)
        // {
        //     StartCoroutine(PlaySequence(index)); // plays when the last astronaut fells
        // }

        //else
        //{
        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            astronautsGameobject[index].gameObject.GetComponent<AudioSource>().Play();
        }
            StartCoroutine(PlaySequence(index));
        //}
        
    }

    //Issues, when wrong option is clicked, the astronaut directly gets off
    //The astronauts don't return on restart

    IEnumerator PlaySequence(int playFallAfter)
    {
        if (playFallAfter == 6)
        {

            float fallLength = anim[playFallAfter].GetCurrentAnimatorStateInfo(0).length;

            yield return new WaitForSeconds(0.6f);

            astronautsGameobject[playFallAfter].SetActive(false);

            GameManager.instance.ParentScreen.SetActive(true);
            GameManager.instance.LoseScreen.SetActive(true);

            if (PlayerPrefs.GetInt("soundEffects") == 1)
            {
                GameManager.instance.LoseScreen.gameObject.GetComponent<AudioSource>().Play();
            }
            GameManager.instance.Restart();

            yield return null;
        }

        else
        {
            float fallLength = anim[playFallAfter].GetCurrentAnimatorStateInfo(0).length;

            yield return new WaitForSeconds(0.9f);

            astronautsGameobject[playFallAfter].SetActive(false);
        }
        
    }


    public void ResetAstronauts()
    {
        Start();
    }

}
