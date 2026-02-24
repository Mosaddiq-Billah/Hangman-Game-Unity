using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class animatorManager : MonoBehaviour
{
    public Image Bottom;
    public Image Pole;
  //  public Image Top;

    public Animator animController;

    [Tooltip("Animator state names in order")]
    public string[] animationStates;

    private int currentIndex = 0;
    private bool isPlaying = false;


    // Start is called before the first frame update
    void Start()
    {
        Bottom.fillAmount = 0;
        Pole.fillAmount = 0;
        //   Top.fillAmount = 0; 

       /* if (animationStates.Length > 0)
        {
            PlayAnimation(0);
        }*/

    }

    // Update is called once per frame
    void Update()
    {
       // if (!isPlaying) return;

        AnimatorStateInfo stateInfo = animController.GetCurrentAnimatorStateInfo(0);

        // Check if animation finished
        /*if (stateInfo.normalizedTime >= 1f && !animController.IsInTransition(0))
        {
            currentIndex++;

            if (currentIndex < animationStates.Length)
            {
                PlayAnimation(currentIndex);
            }
            else
            {
                isPlaying = false;
                Debug.Log("Animation sequence finished");
            }
        }*/

        if (stateInfo.normalizedTime >= 1f)
        {
            animController.SetBool("bottom", true);
        }

    }


    void PlayAnimation(int index)
    {
        animController.Play(animationStates[index], 0, 0f);
        isPlaying = true;

        animController.SetBool("bottom", true);

    }

}
