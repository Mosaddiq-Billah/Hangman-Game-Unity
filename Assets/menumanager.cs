using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menumanager : MonoBehaviour
{

    public static menumanager instance;


    [SerializeField] Button PlayButton;

    public bool isTick; //For BG music
    public bool isTick2; //For sound effects
    public Sprite tickimg;
    public Sprite crossimg;

    

    //For fade out animation of the screen
    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] float fadeDuration = 1f; //1.00


    [Header("Background Themes")]
    [SerializeField] GameObject[] BackgroundTheme_btns;


    [Header("Sounds")]
    [SerializeField] AudioClip[] SoundEffects;


    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        GameManager.CompetitionMode = false;
        GameManager.JourneyMode = false;

      //  PlayButton.onClick.AddListener(LoadPlayScene);


        if (!PlayerPrefs.HasKey("ThemeSelected"))
        {
            PlayerPrefs.SetInt("ThemeSelected", 0);
        }

        else
        {
            PlayerPrefs.GetInt("ThemeSelected");
        }


        PlayerPrefs.SetInt("JourneyMode", 0);
        PlayerPrefs.SetInt("competition", 2);

        if(PlayerPrefs.GetInt("BGMusic") == 0)
        {
            this.gameObject.GetComponent<AudioSource>().enabled = false;
        }

        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
            this.gameObject.GetComponent<AudioSource>().enabled = true;
            this.gameObject.GetComponent<AudioSource>().Play();
        }

        Debug.Log("menu background music " + PlayerPrefs.GetInt("BGMusic"));
        Debug.Log("menu background sound" + PlayerPrefs.GetInt("soundEffects"));
    }

   public void LoadPlayScene()
    {
        // SceneManager.LoadScene(1);
        GameManager.CompetitionMode = false;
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

    public void ChangeSprite(Button btn)
    {
        Image img = btn.GetComponent<Image>();

        isTick = !isTick; // toggle state
        img.sprite = isTick ? tickimg : crossimg;


    }

    public void ChangeEffectSprite(Button btn)
    {
        Image img = btn.GetComponent<Image>();

        isTick2 = !isTick2; // toggle state
        img.sprite = isTick2 ? tickimg : crossimg;
    }

    //Competition Mode button

    public void CompetitionMode()
    {
        GameManager.CompetitionMode = true;
        GameManager.JourneyMode = false; //Also do the same for the ONE PLAYER MODE TOO

        PlayerPrefs.SetInt("JourneyMode", 0);

        StartCoroutine(FadeAndLoad());
    }



    public void OnBackgroundSelection(int index)
    {
        foreach (GameObject go in BackgroundTheme_btns)
        {
            go.transform.GetChild(0).gameObject.SetActive(false);
          //  go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle &= ~FontStyles.Underline;
            go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
           // go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.Italic;
           // go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.Bold;
            //go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.UpperCase;
            //go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.Strikethrough;
            //go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.Highlight;
            //go.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = ~FontStyles.Highlight;
        }

        BackgroundTheme_btns[index].gameObject.transform.GetChild(0).gameObject.SetActive(true);
        BackgroundTheme_btns[index].gameObject.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Underline;


        PlayerPrefs.SetInt("ThemeSelected", index);



    }


    //For category Selection buttons
    //Plus allowing the PlayerPref to set the theme in the game manager

    public void WordSelection(int categoryIndex)
    {

        string categoryWord = string.Empty;

        switch (categoryIndex)
        {
            case 1:
                categoryWord = "Tech";
                break;
            case 2:
                categoryWord = "Animals";
                break;
            case 3:
                categoryWord = "Cars";
                break;
            case 4:
                categoryWord = "Fruits";
                break;
            case 5:
                categoryWord = "Countries";
                break;
            case 6:
                categoryWord = "Sports";
                break;
            case 7:
                categoryWord = "Food";
                break;
            case 8:
                categoryWord = "Personalities";
                break;
            case 9:
                categoryWord = "Professions";
                break;
            case 10:
                categoryWord = "Body Parts";
                break;
            case 11:
                categoryWord = "Holidays";
                break;
            case 12:
                categoryWord = "Books";
                break;
            case 13:
                categoryWord = "Movies Genre";
                break;
            case 14:
                categoryWord = "Abstract";
                break;
            default:
                break;
            }
            

        GameManager.CompetitionMode = false;
        GameManager.JourneyMode = false;

        PlayerPrefs.GetInt("competition", 2);

        string category = Levels_script.instance.Level[categoryIndex];

        PlayerPrefs.SetString("SelectedCategory", category);

        Debug.Log("category is: " + category);

        StartCoroutine(FadeAndLoad());
    }


    public void CompetitionModeEnable()
    {
        GameManager.CompetitionMode = true;
        GameManager.JourneyMode = false;

        PlayerPrefs.GetInt("competition", 1);
    }


}
