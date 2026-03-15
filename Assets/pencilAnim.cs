using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pencilAnim : MonoBehaviour
{

    Animator anim;

    AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (gameObject.activeInHierarchy)
        {
            anim = GetComponent<Animator>();
            StartCoroutine(PlaySequence());
        }

        
    }

    System.Collections.IEnumerator PlaySequence()
    {
        if (audioSource.gameObject.activeInHierarchy)
        {
            audioSource.Play();
        }
        // Wait for StateA duration
        yield return new WaitForSeconds(0.5f);
        audioSource.Stop();
        anim.SetBool("1", false);

        if (audioSource.gameObject.activeInHierarchy)
        {
            audioSource.Play();
        }
        // Reset bool so it can be reused
        yield return null;
        anim.SetBool("2", false);
        audioSource.Stop();

        // Wait for StateB duration
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("3", false);

        if (audioSource.gameObject.activeInHierarchy)
        {
            audioSource.Play();
        }

            // this.gameObject.SetActive(false);

            // yield return null;
            // anim.SetBool("Next", false);


            yield return new WaitForSeconds(2f);
        audioSource.Stop();
        this.gameObject.SetActive(false);
        //GameManager.instance.InitializeButtons();
        GameManager.instance.ShowBeginScreen();
        

    }
}
