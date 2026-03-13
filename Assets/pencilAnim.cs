using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pencilAnim : MonoBehaviour
{

    Animator anim;

    // Start is called before the first frame update
    void Start()
    {

        if (gameObject.activeInHierarchy)
        {
            anim = GetComponent<Animator>();
            StartCoroutine(PlaySequence());
        }

        
    }

    System.Collections.IEnumerator PlaySequence()
    {
        // Wait for StateA duration
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("1", false);

        // Reset bool so it can be reused
        yield return null;
        anim.SetBool("2", false);

        // Wait for StateB duration
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("3", false);

        // this.gameObject.SetActive(false);

        // yield return null;
        // anim.SetBool("Next", false);


        yield return new WaitForSeconds(2f);
        this.gameObject.SetActive(false);
        //GameManager.instance.InitializeButtons();
        GameManager.instance.ShowBeginScreen();
        

    }
}
