using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menumanager : MonoBehaviour
{
    [SerializeField] Button PlayButton;

    // Start is called before the first frame update
    void Start()
    {
        PlayButton.onClick.AddListener(LoadPlayScene);
    }

   public void LoadPlayScene()
    {
        SceneManager.LoadScene(1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }



}
