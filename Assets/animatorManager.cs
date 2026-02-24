using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class animatorManager : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(DrawSequence());
    }

    //USE EACH OBJECT FOR DIFFERENT FRAMEE.. DONT OVERLAP IT

    //CREATE A NEW SCENE AND CHECK ANY YOUTUBE VIDEO IF THERE IS ANYTHING ABOUT LINE ANIMATION FOR CONVENIENCE

    System.Collections.IEnumerator DrawSequence()
    {
        anim.SetBool("1", true);
        yield return new WaitForSeconds(1f);


        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        /*  anim.SetBool("DrawLine2", true);
          yield return new WaitForSeconds(1f);

          anim.SetBool("DrawLine3", true);*/
    }

}
