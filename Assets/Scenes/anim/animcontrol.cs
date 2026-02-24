using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animcontrol : MonoBehaviour
{

    public Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.normalizedTime >= 1f && !animator.IsInTransition(0))
        {
            animator.SetBool("1", true);
        }
    }
}
