using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class onEnable_pencil : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<AudioSource>().Play();
    }
}
