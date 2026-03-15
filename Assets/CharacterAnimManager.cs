using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterAnimManager : MonoBehaviour
{

    public static CharacterAnimManager Instance;

    Animator animator;

    public GameObject pencil;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false;
        pencil.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void StartAnimation(int index)
    {
        /*animator.enabled = true;

        Debug.Log("//");

        if (index == 0) //rope
        {
            animator.Play("Rope");
            StartCoroutine(DisableAfter("Rope"));
        }

        if (index == 1) //head
        {
            animator.Play("head");
            StartCoroutine(DisableAfter("head"));
        }

        if (index == 2) //body
        {
            animator.Play("body");
            StartCoroutine(DisableAfter("body"));
        }

        if (index == 3) //left arm
        {
            animator.Play("lefthand");
            StartCoroutine(DisableAfter("lefthand"));
        }

        if (index == 4) //right arm
        {
            animator.Play("righthand");
            StartCoroutine(DisableAfter("righthand"));
        }

        if (index == 5) //left leg
        {
            animator.Play("leftleg");
            StartCoroutine(DisableAfter("leftleg"));
        }

        if (index == 6) //right leg
        {
            animator.Play("rightleg");
            StartCoroutine(DisableAfter("rightleg"));
        }*/


        animator.enabled = true;
        pencil.SetActive(true);
        string animName = "";

        switch (index)
        {
            case 0: animName = "Rope"; break;
            case 1: animName = "head"; break;
            case 2: animName = "body"; break;
            case 3: animName = "lefthand"; break;
            case 4: animName = "righthand"; break;
            case 5: animName = "leftleg"; break;
            case 6: animName = "rightleg"; break;
        }

        StartCoroutine(PlaySequence(animName, index == 6)); // right leg triggers fall
    }


    /* IEnumerator DisableAfter(string stateName)
     {
         yield return null; // wait 1 frame so animator updates

         float length = animator.GetCurrentAnimatorStateInfo(0).length;
         yield return new WaitForSeconds(length);

         if (stateName == "head")
         {
             animator.Play("Fall Animation"); //play fall

         }

         if (stateName == "Fall Animation")
         {
             GameManager.instance.InitializeGame();
         }

         animator.enabled = false;
     }*/

    IEnumerator PlaySequence(string animName, bool playFallAfter)
    {
        animator.Play(animName, 0, 0f);

        yield return null; // let animator update

        float length = animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(length);

        if (playFallAfter)
        {
            pencil.SetActive(false);
            animator.Play("Fall Animation", 0, 0f);

            if (PlayerPrefs.GetInt("soundEffects") == 1)
            {
                GetComponent<AudioSource>().Play();
            }

            yield return null;

            float fallLength = animator.GetCurrentAnimatorStateInfo(0).length;
            yield return new WaitForSeconds(fallLength);

            // GameManager.instance.InitializeGame();
            GameManager.instance.ParentScreen.SetActive(true);
            GameManager.instance.LoseScreen.SetActive(true);

            GameManager.instance.LoseScreen.gameObject.GetComponent<AudioSource>().Play();

           // GameManager.instance.RoundRestart();
            GameManager.instance.Restart();
        }

        animator.enabled = false;
        pencil.SetActive(false);
    }


}
