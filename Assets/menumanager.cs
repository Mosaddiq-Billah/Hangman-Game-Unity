using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menumanager : MonoBehaviour
{
    [SerializeField] Button PlayButton;

    bool isTick = true;
    [SerializeField] Sprite tickimg;
    [SerializeField] Sprite crossimg;


    //For fade out animation of the screen
    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] float fadeDuration = 1f; //1.00

    // Start is called before the first frame update
    void Start()
    {
        PlayButton.onClick.AddListener(LoadPlayScene);
    }

   public void LoadPlayScene()
    {
        // SceneManager.LoadScene(1);

        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad()
    {
        float time = 0;

        fadeGroup.blocksRaycasts = true;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            fadeGroup.alpha = time / fadeDuration;
            yield return null;
        }

        SceneManager.LoadScene(1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeSprite(Button btn)
    {
        Image img = btn.GetComponent<Image>();

        isTick = !isTick; // toggle state
        img.sprite = isTick ? tickimg : crossimg;
    }



}
