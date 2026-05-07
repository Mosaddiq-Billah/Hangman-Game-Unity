using DG.Tweening;
using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using TMPro; // for TMP_Text
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.UIElements;
//using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Cartoon Background Parent")]
    [SerializeField] GameObject HangmanParent;

    [Header("Astronaut Background Parent")]
    [SerializeField] GameObject Astronaut_HangmanParent;

    [SerializeField] GameObject wordContainer;
    [SerializeField] GameObject keyboardContainer;
    public GameObject keyboard_lastBTNS;
    [SerializeField] GameObject letterContainer;
    [SerializeField] public GameObject[] HangmanStages;

    [Header("Astronauts Hangman")]
    [SerializeField] public GameObject[] AstronautsStages;

    [SerializeField] GameObject letterButton;

    [Header("Words Content File")]
    [SerializeField] TextAsset possibleWord;
    WordCollection wordCollection;

    [SerializeField] string word;
    private int incorrectGuesses, correctGuesses;

    //Health Manager
    [SerializeField] Image[] healthIcons;
    [SerializeField] TextMeshProUGUI healthNumberTxt;
    [SerializeField] GameObject Healthbar;
    [SerializeField] int HealthCost = 100;

    private int healthremaining = 1;

    //coin Manager
    [SerializeField] TextMeshProUGUI coinsText;
    [SerializeField] int coinsValue;
    [SerializeField] GameObject coinBar;

    //Hint Manager
    [SerializeField] Button hintButton;
    [SerializeField] int hintCost = 100;
    [SerializeField] int remaininghints;
    [SerializeField] TextMeshProUGUI hintNumberTxt;
    [SerializeField] GameObject Hintbar;

    //Keyboard Buttons
    [SerializeField] Button[] btns;

    //Menu Button
    [SerializeField] Button menuButton;

    //Screens
    [SerializeField] public GameObject ParentScreen;
    [SerializeField] public GameObject BeginScreen;
    [SerializeField] public GameObject SuccessScreen;
    [SerializeField] public GameObject LoseScreen;

    //Panels
    [SerializeField] public GameObject ParentPanel;

    //Success Score Panel
    [SerializeField] GameObject SuccessScorePanel;
    [SerializeField] public GameObject LoseScorePanel;


    [Header("CompetitionMode")]
    //Bot Manager
    [SerializeField] int numberOfBots = 3;
    private BotPlayer[] bots;

    


    public static bool CompetitionMode;

    public GameObject RankPanel_Parent;
    public GameObject RankTitle;

    [SerializeField] private Image CompetitionFill_image_Level;
    [SerializeField] private TextMeshProUGUI Competition_text_level;



    //Screen for Winning the competition
    public GameObject CompetitionWinner_Panel;
    public TextMeshProUGUI CompetitionWinner_Name;

    [Header("Title Category")]
    [SerializeField] TextMeshProUGUI CategoryTitle;

    //public void ModeType()
    //{
    //    CompetitionMode = !CompetitionMode;
    //}



    [Header("Journey Mode")]
    [SerializeField] public static bool JourneyMode;
    [SerializeField]  int JourneyRounds;


    [Header("Themes Background Parent")]
    [SerializeField] GameObject SketchBackground;
    [SerializeField] GameObject AstronautBackground;


    [Header("MusicManager")]
    [SerializeField] AudioSource BackgroundMusic;
    private void Awake()
    {
        instance = this;
    }


    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Background Music " + PlayerPrefs.GetInt("BGMusic"));
        Debug.Log("Sound Effects " + PlayerPrefs.GetInt("soundEffects"));

        //Debug.Log("Journey mode: " + JourneyMode);
        //Debug.Log("CompetitionMode: " + CompetitionMode);

        //if (JourneyMode)
        //{
        //    PlayerPrefs.SetInt("ThemeSelected", Random.Range(0, 2));
        //}

        if (PlayerPrefs.GetInt("ThemeSelected") == 0)
        {
            SketchBackground.SetActive(true);
            AstronautBackground.SetActive(false);

            HangmanParent.SetActive(true);
            Astronaut_HangmanParent.SetActive(false);

            foreach (GameObject HangmanStage in HangmanStages)
            {
                HangmanStage.SetActive(true);
                //HangmanStage.transform.GetChild(0).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(1).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(2).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(3).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(4).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(5).gameObject.SetActive(true);
                //HangmanStage.transform.GetChild(6).gameObject.SetActive(true);
            }

            foreach (GameObject astronaut in AstronautsStages)
            {
                astronaut.SetActive(false);
            }

        }

        if (PlayerPrefs.GetInt("ThemeSelected") == 1)
        {
            SketchBackground.SetActive(false);
            AstronautBackground.SetActive(true);

            HangmanParent.SetActive(false);
            Astronaut_HangmanParent.SetActive(true);

            foreach (GameObject HangmanStage in HangmanStages)
            {
                HangmanStage.SetActive(false);
            }

            foreach (GameObject astronaut in AstronautsStages)
            {
                astronaut.SetActive(true);
            }
        }



        wordCollection = JsonUtility.FromJson<WordCollection>(possibleWord.text);


        //Checking if whether it is journey mode
        int journeymode = PlayerPrefs.GetInt("JourneyMode");

        if(journeymode == 0)
        {
            JourneyMode = false;
        }

        if (journeymode == 1)
        {
            JourneyMode = true;
        }

        Debug.Log("//" + journeymode);
        
        

        // InitializeButtons();

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].gameObject.SetActive(false);
            
            btns[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;
            
        }

        
            

        wordContainer.SetActive(false);

        hintButton.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(false);
        coinBar.gameObject.SetActive(false);
        Healthbar.gameObject.SetActive(false);
        Hintbar.gameObject.SetActive(false);

        RankPanel_Parent.SetActive(false);
        RankTitle.SetActive(false);
        
        CategoryTitle.gameObject.SetActive(false);


       // InitializeGame();

        /* if (CompetitionMode)
         {
             StartCompetition();
         }

         else
         {
             InitializeGame();
         }*/

        hintButton.onClick.AddListener(UseHint);


        //PlayerPrefs for Stats

        if (!PlayerPrefs.HasKey("CorrectGuesses")
            && !PlayerPrefs.HasKey("Incorrect")
            && !PlayerPrefs.HasKey("Perfect")
            && !PlayerPrefs.HasKey("TotalRounds")
            && !PlayerPrefs.HasKey("UserLevel")
            && !PlayerPrefs.HasKey("coins"))
        {
            PlayerPrefs.SetInt("CorrectGuesses", 0);
            PlayerPrefs.SetInt("Incorrect", 0);
            PlayerPrefs.SetInt("Perfect", 0);
            PlayerPrefs.SetInt("TotalRounds", 0);

            PlayerPrefs.SetFloat("level", 0f);

            PlayerPrefs.SetInt("coins", 100);
        }

        else
        {
            PlayerPrefs.GetInt("CorrectGuesses");
            PlayerPrefs.GetInt("Incorrect");
            PlayerPrefs.GetInt("Perfect");
            PlayerPrefs.GetInt("TotalRounds");

            PlayerPrefs.GetFloat("level");

            PlayerPrefs.GetInt("coins");
            
        }


        if (!PlayerPrefs.HasKey("Stars"))
        {
            PlayerPrefs.SetInt("Stars", 0);
        }

        else
        {
            PlayerPrefs.GetInt("Stars");
        }

    }

    public void UseHint()
    {
        //if (coinsValue < hintCost)
        if (remaininghints == 0)
        {
            Debug.Log("Less coins");
            //return;
            HintPanel();
            return;
        }

       // coinsValue -= hintCost;
        remaininghints--;
        UpdateHintUI();

        int hiddenIndex = Random.Range(0, word.Length);
        string hintword = word[hiddenIndex].ToString();

        var letters = wordContainer.GetComponentsInChildren<TextMeshProUGUI>();

        while (wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[hiddenIndex].text != "")
        {
            hiddenIndex = Random.Range(0, word.Length);
            hintword = word[hiddenIndex].ToString();

            //add a case if there is no hidden index then it must break the loop and get out of this function by using if and then return
            //Might not be required because it is working till now, but lets see if it happens, this above comment will help to remember
        }

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i].ToString() == hintword && letters[i].text == "") // only fill hidden ones
            {
                letters[i].text = hintword;
                correctGuesses++;

                foreach (Button child in keyboardContainer.GetComponentsInChildren<Button>())
                {
                    if (child.GetComponentInChildren<TextMeshProUGUI>().text == hintword)
                    {
                        child.interactable = false;
                        child.GetComponent<Image>().color = Color.green;
                    }
                }
            }
        }

       // coinsText.text = coinsValue.ToString();
        coinsText.text = PlayerPrefs.GetInt("coins").ToString();
        CheckOutcome();
    }


    //The Screen Parent is blocking the buttons to be pressed.
    public void ShowBeginScreen()
    {
        ParentScreen.SetActive(true);

        ParentScreen.transform.GetChild(0).gameObject.SetActive(true);

        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            ParentScreen.transform.GetChild(0).gameObject.GetComponent<AudioSource>().Play();
        }

        if (PlayerPrefs.GetInt("soundEffects") == 0)
        {
            ParentScreen.transform.GetChild(0).gameObject.GetComponent<AudioSource>().enabled = false;
            ParentScreen.transform.GetChild(0).gameObject.GetComponent<AudioSource>().Stop();
        }
        

       // BeginScreen.SetActive(true);


        //CanvasGroup cg = BeginScreen.GetComponent<CanvasGroup>();
       // RectTransform rect = BeginScreen.GetComponent<RectTransform>();
        CanvasGroup cg = ParentScreen.transform.GetChild(0).gameObject.GetComponent<CanvasGroup>();
        RectTransform rect = ParentScreen.transform.GetChild(0).gameObject.GetComponent<RectTransform>();

        // kill old tweens (important if reused)
        rect.DOKill();
        cg.DOKill();

        rect.localScale = Vector3.one * 0.6f;
        cg.alpha = 0;

        cg.DOFade(1, 0.25f);
        rect.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

        Invoke(nameof(Hide), 2f);
    }

    public void Hide()
    {
        ParentScreen.transform.GetChild(0).gameObject.GetComponent<CanvasGroup>().DOFade(0, 0.2f)
          .OnComplete(() => ParentScreen.SetActive(false));

        BeginScreen.SetActive(false);



        InitializeButtons();


        if (CompetitionMode)
        {
            StartCompetition(); //For bots mode

            SetInitialRanking();

        }

        else
        {
            InitializeGame();
        }

        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
            BackgroundMusic.enabled = true;
            BackgroundMusic.Play();
        }

    }

    public void InitializeButtons()
    {
        /*for (int i = 65; i <= 90; i++)
        {
            CreateButton(i);
        }*/



        wordContainer.SetActive(true);
        hintButton.gameObject.SetActive(true);
        menuButton.gameObject.SetActive(true);
        coinBar.gameObject.SetActive(true);
        Healthbar.gameObject.SetActive(true);
        Hintbar.gameObject.SetActive(true);

        CategoryTitle.gameObject.SetActive(true);

        coinsText.text = PlayerPrefs.GetInt("coins").ToString();
        coinsValue = PlayerPrefs.GetInt("coins");

        if (CompetitionMode)
        {
            RankPanel_Parent.SetActive(true);
            RankTitle.SetActive(true);
            coinBar.gameObject.SetActive(false);
            Healthbar.gameObject.SetActive(false);
            Hintbar.gameObject.SetActive(false);
            //hintButton.gameObject.SetActive(false);

            CategoryTitle.gameObject.SetActive(false);
        }

        

        if (Levels_script.JourneyMode)
        {
            CategoryTitle.text = PlayerPrefs.GetString("SelectedCategory");
        }

        if (!Levels_script.JourneyMode || !CompetitionMode)
        {
            CategoryTitle.text = PlayerPrefs.GetString("SelectedCategory");
        }


        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].gameObject.SetActive(true);

            Button temp = btns[i];
            char letter = (char)(65 + i); // 'A' = 65

            temp.GetComponentInChildren<TextMeshProUGUI>().text = letter.ToString();
            temp.onClick.RemoveAllListeners(); // clean old listeners
            temp.onClick.AddListener(() => CheckLetter(letter.ToString(), temp));
        }

        keyboard_lastBTNS.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        //   keyboard_lastBTNS.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        Invoke("ResetLastTwobtns", 0.3f);

    }

    void ResetLastTwobtns()
    {
        keyboard_lastBTNS.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
    }

    public void InitializeGame()
    {
       // keyboard_lastBTNS.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        //if (PlayerPrefs.GetInt("competition") == 0 || PlayerPrefs.GetInt("JourneyMode") == 1)
        //{
        //    JourneyMode = true;
        //    CompetitionMode = false;
        //}

        //if (PlayerPrefs.GetInt("competition") == 1 )
        //{
        //    JourneyMode = false;
        //    CompetitionMode = true;
        //}

        //if (PlayerPrefs.GetInt("competition") == 2)
        //{
        //    PlayerPrefs.SetInt("JourneyMode", 0);
        //    JourneyMode = false;
        //    CompetitionMode = false;
        //}

        Debug.Log("Journey Mode: " + JourneyMode);
        Debug.Log("Competition Mode " + CompetitionMode);

        // coinsText.text = coinsValue.ToString();
        coinsText.text = PlayerPrefs.GetInt("coins").ToString();

        //reset data back to original state
        incorrectGuesses = 0;
        correctGuesses = 0;

        /*if (healthremaining == 0)
        {
            healthremaining = 3;
        }*/

      //  clickedButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;


        UpdateHealthUI();

      //  coinsValue = 1000;

        foreach (Button child in keyboardContainer.GetComponentsInChildren<Button>())
        {
            child.interactable = true;
            child.GetComponent<Image>().color = Color.white;
        }

        //foreach(Transform child in wordContainer.GetComponentsInChildren<Transform>())
        foreach(Transform child in wordContainer.transform)
        {
            Destroy(child.gameObject);
        }

        if (SketchBackground.activeInHierarchy)
        {
            foreach (GameObject stage in HangmanStages)
            {
                stage.SetActive(false);
            }
        }
        //foreach (GameObject stage in HangmanStages)
        //{
        //    stage.SetActive(false);
        //}

        //generate new word
        word = generateWord().ToUpper();
        Debug.Log("Generating word" + word);
        foreach (char letter in word)
        {
            var temp = Instantiate(letterContainer, wordContainer.transform);
            temp.gameObject.transform.localScale = Vector3.zero;
            temp.gameObject.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(wordContainer.GetComponent<RectTransform>()); //added
    }
    /// //////////////////////////////////////////////////////////////////////////////
    public void StartNewRound()
    {

        if(PlayerPrefs.GetInt("BGMusic") == 1)
        {
            BackgroundMusic.enabled = true;
            BackgroundMusic.Play();
        }

        if (!CompetitionMode && !JourneyMode)
        {
            SuccessScorePanel.SetActive(false);
        }

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;
        }





        coinBar.SetActive(true);

        ParentScreen.SetActive(false);

        incorrectGuesses = 0;
        correctGuesses = 0;

        ResetKeyboard();
        ClearWord();
        ResetStages();

        StartNewWord();

       // coinsText.text = coinsValue.ToString();
        coinsText.text = PlayerPrefs.GetInt("coins").ToString();
    }

    public void Restart()
    {
        //Invoke("RoundRestart", 2f);
        Invoke("ShowRoundLostPanel", 2f);
    }

    public void ShowRoundLostPanel()
    {
      //  BackgroundMusic.enabled = false;
      //  BackgroundMusic.Stop();

        LoseScorePanel.SetActive(true);

        StartCoroutine(DelayedPlayAnimation2());
    }

    public void RoundRestart()
    {
        if (PlayerPrefs.GetInt("BGMusic") == 1)
        {
            BackgroundMusic.enabled = true;
            BackgroundMusic.Play();
        }

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;
        }

        coinBar.SetActive(true);
        if (healthremaining == 0)
        {
            showHealthPanel();
            return;
        }




        ParentScreen.SetActive(false);

        incorrectGuesses = 0;
        correctGuesses = 0;

        ResetKeyboard();
        ClearWord();
        ResetStages();

      //  coinsText.text = coinsValue.ToString();
        coinsText.text = PlayerPrefs.GetInt("coins").ToString();

        StartSameWord();


        //if (AstronautBackground.activeInHierarchy)
        //{
        //    astronauts_animation.instance.ResetAstronauts();
        //}

        /*if (healthremaining == 0)
        {
            healthremaining = 3;
        }*/

        UpdateHealthUI();

    }


    private void ResetKeyboard()
    {
        foreach (Button child in keyboardContainer.GetComponentsInChildren<Button>())
        {
            child.interactable = true;
            child.GetComponent<Image>().color = Color.white;
        }
    }

    private void ClearWord()
    {
        foreach (Transform child in wordContainer.transform)
            Destroy(child.gameObject);
    }

    private void ResetStages()
    {
        if (SketchBackground.activeInHierarchy)
        {
            foreach (GameObject stage in HangmanStages)
            {
                stage.SetActive(false);
            }
        }

        if (AstronautBackground.activeInHierarchy)
        {
            astronauts_animation.instance.ResetAstronauts();
        }

       // foreach (GameObject stage in HangmanStages)
       //     stage.SetActive(false);
    }

    private void StartNewWord()
    {
        word = generateWord().ToUpper();

        foreach (char letter in word)
            Instantiate(letterContainer, wordContainer.transform);
    }

    private void StartSameWord()
    {
        foreach (char letter in word)
            Instantiate(letterContainer, wordContainer.transform);
    }

    /// //////////////////////////////////////////////////////////////////////////////

    private void CreateButton(int i)
    {
        // GameObject temp = Instantiate(letterButton, keyboardContainer.transform);


        //  Button temp =  keyboardContainer.GetComponentsInChildren<Button>()[i];

        

        //    temp.GetComponentInChildren<TextMeshProUGUI>().text = ((char)i).ToString(); //Returning the integer value into ASCII



        //    Button btn = temp.GetComponent<Button>();
        // btn.GetComponent<Image>().color = Color.white;

        //temp.GetComponent<Button>().onClick.AddListener(delegate { CheckLetter(((char)i).ToString(), btn); });


        // btns[0].onClick.AddListener(delegate { CheckLetter("Y", btns[0]); });
        // btns[1].onClick.AddListener(delegate { CheckLetter("Z", btns[1]); });

        // foreach (Button button in btns)
        // {

       //FOR LOOP IS NOT A GOOD OPTION HERE
        
        for (int j = 0;  j < btns.Length; j++)
        {
            Button temp = btns[j];

            temp.GetComponentInChildren<TextMeshProUGUI>().text = ((char)i).ToString(); //Returning the integer value into ASCII

            temp.GetComponent<Button>().onClick.AddListener(delegate { CheckLetter(((char)i).ToString(), btns[0]); });
        }

        
       // }

    }


    private string generateWord()
    {
        //string[] wordList = possibleWord.text.Split('\n');
        //string line = wordList[(Random.Range(0, wordList.Length-1))];
        //return line.Substring(0, line.Length - 1);


        string categoryName = PlayerPrefs.GetString("SelectedCategory");

        foreach (Category category in wordCollection.categories)
        {
            if (category.name == categoryName)
            {
                string[] words = category.words;

                string randomWord = words[Random.Range(0, words.Length)];

                return randomWord;
            }
        }
        Debug.Log("Category not found in json file");
        return ""; // fallback if category not found
    }

    [Header("Keyboard Button Sound Effects")]
    public AudioClip correctSound;
    public AudioClip incorrectSound;

    public void CheckLetter(string inputLetter, Button clickedButton)
    {
        bool letterInWord = false;

        if (CompetitionMode)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (inputLetter == word[i].ToString())
                {
                    letterInWord = true;
                    correctGuesses++;
                    wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter; //checks which letter has been got correct //Representing the letter which has been correctly guessed
                    clickedButton.GetComponent<Image>().color = Color.green;

                    clickedButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;

                    // MoveBotToTop();

                    SetRank();

                }
            }
            if (letterInWord == false)
            {
                incorrectGuesses++;

                //  healthremaining--;
                //  UpdateHealthUI();

                HangmanStages[incorrectGuesses - 1].SetActive(true);

                CharacterAnimManager.Instance.StartAnimation(incorrectGuesses - 1);

                clickedButton.GetComponent<Image>().color = Color.red;

                clickedButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;



            }

            //   MoveBotToTop();

            CheckOutcome();
            return;
        }


        for (int i = 0; i < word.Length; i++)
        {
            if(inputLetter == word[i].ToString())
            {
                letterInWord = true;
                correctGuesses++;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter; //checks which letter has been got correct //Representing the letter which has been correctly guessed
                clickedButton.GetComponent<Image>().color = Color.green;

                clickedButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;
            }
        }
        if (letterInWord == false)
        {
            incorrectGuesses++;

          //  healthremaining--;
          //  UpdateHealthUI();

           
           // HangmanStages[incorrectGuesses - 1].SetActive(true);
           // CharacterAnimManager.Instance.StartAnimation(incorrectGuesses-1); //Plays the animation for the pencil
            
            //For adding new theme
            if (SketchBackground.activeInHierarchy)
            {
              CharacterAnimManager.Instance.StartAnimation(incorrectGuesses - 1); //Plays the animation for the pencil
              HangmanStages[incorrectGuesses - 1].SetActive(true);
            }

            if (AstronautBackground.activeInHierarchy)
            {
                astronauts_animation.instance.StartAnimationAstronaut(incorrectGuesses - 1);
            }



            clickedButton.GetComponent<Image>().color = Color.red;

            clickedButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;

         

        }

        if(letterInWord == false)
        {
            if(PlayerPrefs.GetInt("soundEffects") == 1)
            {
                clickedButton.gameObject.GetComponent<AudioSource>().clip = incorrectSound;
                clickedButton.gameObject.GetComponent<AudioSource>().Play();
            }

            
        }

        if (letterInWord == true)
        {
            if (PlayerPrefs.GetInt("soundEffects") == 1)
            {
                clickedButton.gameObject.GetComponent<AudioSource>().clip = correctSound;
                clickedButton.gameObject.GetComponent<AudioSource>().Play();
            }
        }

        CheckOutcome();

       // CharacterAnimManager.Instance.StartAnimation();

    }

    


 




    private void UpdateHealthUI()
    {
        /*for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].enabled = i < healthremaining;
        }*/

        healthNumberTxt.text = "x" + healthremaining.ToString();

    }

    private void UpdateHintUI()
    {
        hintNumberTxt.text = remaininghints.ToString();
    }

    int StarsEarned = 0; //ADDED

    private void CheckOutcome()
    {
       // TextMeshProUGUI[] letters = wordContainer.GetComponentsInChildren<TextMeshProUGUI>();
       
        if (CompetitionMode)
        {
            if (correctGuesses == word.Length)
            {
                //  MoveBotToTop();
               BotFinished();

                PlayerPrefs.SetInt("CorrectGuesses", PlayerPrefs.GetInt("CorrectGuesses") + 1);
                PlayerPrefs.SetInt("TotalRounds", PlayerPrefs.GetInt("TotalRounds") + 1);

                if (incorrectGuesses == 0)
                {
                    PlayerPrefs.SetInt("Perfect", PlayerPrefs.GetInt("Perfect") + 1);
                }

            }

            if (incorrectGuesses == HangmanStages.Length || incorrectGuesses == AstronautsStages.Length) //lose
            {
                
              Debug.Log("Lose");

                PlayerPrefs.SetInt("Incorrect", PlayerPrefs.GetInt("Incorrect") + 1);
                PlayerPrefs.SetInt("TotalRounds", PlayerPrefs.GetInt("TotalRounds") + 1);
            }

            return;
        }


        if (correctGuesses == word.Length) //win
        {
            for (int i =0; i < word.Length; i++)
            {
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.green;
              //  letters[i].color = Color.green;
            }

              coinsValue += 500;
            PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 500);
            //coinsValue = PlayerPrefs.GetInt("coins");

            //  Invoke("InitializeGame", 1f); //wait 3 sec
            Debug.Log("Win");

            //Commented for adding the WINNING SCORE PANEL

            // ParentScreen.SetActive(true);
            // SuccessScreen.SetActive(true);

            // Invoke("StartNewRound", 2f); //wait 6 sec

            if (JourneyMode)
            {
                

                //Check if it is not an already unlocked Level
                int selectedLevel = PlayerPrefs.GetInt("SelectedLevel");
                int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel");


                string starKey = "LevelStars_" + selectedLevel;

                int previousStars = PlayerPrefs.GetInt(starKey, 0);

                Dictionary<int, string> Level = new Dictionary<int, string>()
                 {
                    {0, "Tech"},
                    {1, "Animals"},
                    {2, "Cars"},
                    {3, "Fruits"},
                    {4, "Countries"},
                    {5, "Sports" },
                    {6, "Food" },
                    {7, "Personalities" },
                    {8, "Professions" },
                    {9, "Body Parts" },
                    {10, "Holidays"},
                    {11, "Books" },
                    {12, "Movies Genre" },
                    {13, "Abstract" }
                 };

                //PlayerPrefs.SetInt("UnlockedLevel", PlayerPrefs.GetInt("UnlockedLevel")+1);

                if (selectedLevel == unlockedLevel)
                {
                    PlayerPrefs.SetInt("UnlockedLevel", unlockedLevel + 1);
                }

                //if (StarsEarned > previousStars)
                //{
                //    PlayerPrefs.SetInt(starKey, StarsEarned);
                //}

            }

            PlayerPrefs.SetInt("CorrectGuesses", PlayerPrefs.GetInt("CorrectGuesses")+1);
            PlayerPrefs.SetInt("TotalRounds", PlayerPrefs.GetInt("TotalRounds") + 1);

            if (incorrectGuesses == 0)
            {
                PlayerPrefs.SetInt("Perfect", PlayerPrefs.GetInt("Perfect") + 1);

                if (JourneyMode)
                {

                    int selectedLevel = PlayerPrefs.GetInt("SelectedLevel");
                    int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel");


                    string starKey = "LevelStars_" + selectedLevel;

                    int previousStars = PlayerPrefs.GetInt(starKey, 0);


                    StarsEarned = 3;
                    // PlayerPrefs.SetInt("Stars", 3);

                    if (StarsEarned > previousStars)
                    {
                        PlayerPrefs.SetInt(starKey, StarsEarned);
                    }

                   // PlayerPrefs.SetInt(starKey, starsEarned);
                }
            }

            if(JourneyMode && incorrectGuesses > 0)
            {
                int selectedLevel = PlayerPrefs.GetInt("SelectedLevel");
                int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel");


                string starKey = "LevelStars_" + selectedLevel;

                int previousStars = PlayerPrefs.GetInt(starKey, 0);


                StarsEarned = 2;
                // PlayerPrefs.SetInt("Stars", 3);

                if (StarsEarned > previousStars)
                {
                    PlayerPrefs.SetInt(starKey, StarsEarned);
                }

                
               // PlayerPrefs.SetInt("Stars", 2);
            }


            if (!CompetitionMode)
            {
                ShowSuccessPanel();
            }
            
        }

      //  if (incorrectGuesses == HangmanStages.Length || healthremaining == 0) //lose
        if (incorrectGuesses == HangmanStages.Length || incorrectGuesses == AstronautsStages.Length) //lose
        {
            healthremaining--;
            UpdateHealthUI();

            for (int i = 0; i < word.Length; i++)
            {
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.red;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = word[i].ToString();
                //  letters[i].color = Color.green;
            }

            PlayerPrefs.SetInt("Incorrect", PlayerPrefs.GetInt("Incorrect") + 1);
            PlayerPrefs.SetInt("TotalRounds", PlayerPrefs.GetInt("TotalRounds") + 1);
            Debug.Log("Lose");

            
          //  Invoke("InitializeGame", 1f); //wait 3 sec
        }
    }


    //Hint Functionality
    public void HintPanel()
    {
        ParentPanel.SetActive(true);
        ParentPanel.transform.GetChild(1).gameObject.SetActive(true);
    }

    public void BuyHints()
    {
        coinsValue -= hintCost;

        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") - hintCost);

        remaininghints++;
        UpdateHintUI();

        //Also update the Coins text;

        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(1).gameObject.SetActive(false);
    }

    //Increment hints from Ad reward

    public void IncreaseHints()
    {

        if (AdManager.Instance.rewardedAd != null)
        {
            AdManager.Instance.ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }

        remaininghints += 3;
        UpdateHintUI();

        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(1).gameObject.SetActive(false);
    }

    public void IncreaseCoins()
    {

        if (AdManager.Instance.rewardedAd != null)
        {
            AdManager.Instance.ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }


        coinsValue += 1000;
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 1000);

        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(0).gameObject.SetActive(false);

        coinsText.text = coinsValue.ToString();
    }
    
    public void LoadMenu()
    {
        // SceneManager.LoadScene(0);
        StartCoroutine(FadeAndLoad());
        
        PlayerPrefs.Save();
    }
    
    //For fade out animation of the screen
    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] float fadeDuration = 1f;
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

        SceneManager.LoadScene(0);
    }



    public void showHealthPanel()
    {
        ParentPanel.SetActive(true);
        ParentPanel.transform.GetChild(2).gameObject.SetActive(true);
    }

    public void BuyHealth()
    {
        coinsValue -= HealthCost;

        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") - HealthCost);

        healthremaining += 3;
        UpdateHealthUI();
        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(2).gameObject.SetActive(false);

        RoundRestart();
    }

    public void IncreaseHealth()
    {
        if (AdManager.Instance.rewardedAd != null)
        {
            AdManager.Instance.ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }

        healthremaining += 3;
        UpdateHealthUI();
        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(2).gameObject.SetActive(false);

        RoundRestart();
    }

    void ShowSuccessPanel()
    {
        ParentScreen.SetActive(true);
        SuccessScreen.SetActive(true);

        if (PlayerPrefs.GetInt("soundEffects") == 1)
        {
            SuccessScreen.gameObject.GetComponent<AudioSource>().Play();
        } 
        // Invoke("StartNewRound", 2f); //wait 6 sec

        //Access the Winning Screen Text object
        ParentScreen.transform.GetChild(1).gameObject.SetActive(true);

        CanvasGroup cg = ParentScreen.transform.GetChild(1).gameObject.GetComponent<CanvasGroup>();
        RectTransform rect = ParentScreen.transform.GetChild(1).gameObject.GetComponent<RectTransform>();

        rect.DOKill();
        cg.DOKill();

        rect.localScale = Vector3.one * 0.6f;
        cg.alpha = 0;

        cg.DOFade(1, 0.25f);
        rect.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

        Invoke(nameof(HideSuccessScreen), 2f);
    }
    public TMP_Text coinText;   // assign in inspector
    public int targetCoins = 500;
    public float duration = 0.2f; // animation time

    [Header("Success/Lose Panel")]
    //Progress Bar
    [SerializeField] private Image fillImage;
    [SerializeField] private Image fillImage2;
    [SerializeField] private float fillDuration = 1f;
    [SerializeField] private float fillDuration2 = 0.5f;
    [SerializeField] private float bounceStrength = 0.2f;
    [SerializeField] private float bounceDuration = 0.3f;
    [SerializeField] private float resetDelay = 0.1f;
    [SerializeField] private bool loop = false;
    [SerializeField] private int level;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI levelText2;

    [SerializeField] Button NextRound_btn;
    [SerializeField] TextMeshProUGUI NextRoundBtn_text;


    private Sequence sequence;

    [SerializeField] ParticleSystem confetti;
    void HideSuccessScreen()
    {
        ParentScreen.transform.GetChild(1).gameObject.GetComponent<CanvasGroup>().DOFade(0, 0.2f)
          .OnComplete(() => ParentScreen.transform.GetChild(1).gameObject.SetActive(false));

        SuccessScorePanel.SetActive(true);
        confetti.Play();

        coinBar.SetActive(false);

        levelText.text = "Level: " + PlayerPrefs.GetFloat("level").ToString();

        if (PlayerPrefs.GetInt("JourneyMode") == 0 || !JourneyMode)
        {
            NextRoundBtn_text.text = "Next Round";
            NextRound_btn.onClick.AddListener(StartNewRound);
        }
       // NextRoundBtn_text.text = "Next Round";
       // NextRound_btn.onClick.AddListener(StartNewRound);

        if (JourneyMode || PlayerPrefs.GetInt("JourneyMode") == 1)
        {
            NextRoundBtn_text.text = "New Journey";
            NextRound_btn.onClick.AddListener(NextJourneyButton);
        }

        StartCoroutine(CountCoins());

        StartCoroutine(DelayedPlayAnimation());
    }

    public void NextJourneyButton()
    {
        if (JourneyMode)
        {
            SuccessScorePanel.SetActive(false);
        }

        SceneManager.LoadScene(0);
    }

    IEnumerator DelayedPlayAnimation()
    {
        yield return null; // wait 1 frame
        PlayAnimation();
    }

    IEnumerator CountCoins()
    {
        int startValue = 0;
        float elapsed = 0f;

        while (elapsed < duration * 2)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration * 2); // ensures it reaches 1
            int currentValue = Mathf.RoundToInt(Mathf.Lerp(startValue, targetCoins, t));

            coinText.text = currentValue.ToString();
            yield return null;
        }

        coinText.text = targetCoins.ToString();

        yield return null; // wait 1 frame
        CountCoinsDOTween();

    }

    public void CountCoinsDOTween()
    {
        int startValue = 0;

        DOTween.To(
            () => startValue,          // getter
            x =>                     // setter
            {
                startValue = x;
                coinText.text = x.ToString();
            },
            targetCoins,              // end value
            duration                  // duration
        ).SetEase(Ease.Linear);
    }

    public void PlayAnimation()
    {
        if (!CompetitionMode)
        {

            level++;

            PlayerPrefs.SetFloat("level", PlayerPrefs.GetFloat("level") + 1);

            fillImage.fillAmount = 0f;

            sequence?.Kill(); // kill previous sequence if exists
            sequence = DOTween.Sequence();

            //Need to check whether if the player has lost one match 
            //then wins the next match so the bar can fill accordingly half

            //if (level % 1 == 0.5)
            //{
            //    fillImage.fillAmount = 0.5f;
            //}

            // Fill animation
            sequence.Append(
                fillImage.DOFillAmount(1f, fillDuration).SetEase(Ease.OutCubic)
            );

            // Bounce the fill bar
            sequence.Append(
                fillImage.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );


            // Change level text after fill is complete
            sequence.AppendCallback(() =>
            {
                //  levelText.text = "Level " + level.ToString();
                levelText.text = "Level " + PlayerPrefs.GetFloat("level").ToString();
            });

            // Bounce the level text
            sequence.Append(
                levelText.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Small delay then reset
            sequence.AppendInterval(resetDelay);
            sequence.AppendCallback(() => fillImage.fillAmount = 0f);

            // Reset scale (optional)
            sequence.AppendCallback(() =>
            {
                fillImage.transform.localScale = Vector3.one;
                levelText.transform.localScale = Vector3.one;
            });

            // Loop if needed
            // if (loop)
            //   sequence.SetLoops(-1, LoopType.Restart);
        }
    }


    IEnumerator DelayedPlayAnimation2()
    {
        yield return null; // wait 1 frame
        PlayAnimationLosefill();
    }

    //For Round Lost
    public void PlayAnimationLosefill()
    {
        if (!CompetitionMode)
        {
            // level++;
            PlayerPrefs.SetFloat("level", PlayerPrefs.GetFloat("level") + 0.5f);
            // levelText2.text = "Level " + level.ToString();
            levelText2.text = "Level " + PlayerPrefs.GetFloat("level");

            fillImage2.fillAmount = 0f;

            sequence?.Kill(); // kill previous sequence if exists
            sequence = DOTween.Sequence();

            // Fill animation
            sequence.Append(
                fillImage2.DOFillAmount(0.5f, fillDuration2).SetEase(Ease.OutCubic)
            );

            // Bounce the fill bar
            sequence.Append(
                fillImage2.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Change level text after fill is complete
            /* sequence.AppendCallback(() =>
             {
                // level++;

                 levelText2.text = "Level " + level.ToString();
             });*/

            // Bounce the level text
            sequence.Append(
                levelText2.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Small delay then reset
            // sequence.AppendInterval(resetDelay);
            // sequence.AppendCallback(() => fillImage2.fillAmount = 0f);

            // Reset scale (optional)
            sequence.AppendCallback(() =>
            {
                fillImage2.transform.localScale = Vector3.one;
                levelText2.transform.localScale = Vector3.one;
            });

            // Loop if needed
            // if (loop)
            //   sequence.SetLoops(-1, LoopType.Restart);
        }
    }

    /*  private void OnDestroy()
      {
          sequence?.Kill();
      }*/


    /*  public RectTransform startPoint;
      public RectTransform hintBarIcon;
      public GameObject hintFlyPrefab;
      public Canvas canvas;

      public void PlayHintFly()
      {
          // spawn icon under canvas (NOT inside layout groups)
          GameObject icon = Instantiate(hintFlyPrefab, canvas.transform);

          RectTransform iconRect = icon.GetComponent<RectTransform>();

          // set start position
          iconRect.position = startPoint.position;
          iconRect.localScale = Vector3.one * 0.8f;

          // animate to target
          iconRect.DOMove(hintBarIcon.position, 0.6f)
              .SetEase(Ease.InOutQuad);

          iconRect.DOScale(0.3f, 0.6f);

          // destroy after animation
          Destroy(icon, 0.65f);
      }*/



    void StartCompetition()
    {
        // Time.timeScale = 1; //ADDED

        Debug.Log("Journey Mode: " + JourneyMode);
        Debug.Log("Competition Mode " + CompetitionMode);


        int botCount = 5;
        bots = new BotPlayer[botCount];

        InitializeGame();



        //---------------------------------------------
        for (int i = 0; i < bots.Length; i++)
        {
           // BotPlayer bot = new BotPlayer("Bot_" + (i + 1), GameManager.instance.word, Random.Range(Time.deltaTime, 0.05f));
            BotPlayer bot = new BotPlayer("Bot_" + (i + 1), GameManager.instance.word, Random.Range(0.5f, 0.9f));

            bots[i] = bot;

            StartCoroutine(bots[i].SolveWord(
                letter => BotGuessLetter(letter, bot),
                () => BotFinished(bot)
            ));
        }
    }

    [SerializeField] GameObject botname; //For testing

    [SerializeField] RectTransform[] botUI; // ADDED

    int occuppiedRank = 0;


    void BotGuessLetter(string letter = null, BotPlayer bot = null)
    {
        Debug.Log(bot.Name + " guessed: " + letter);

        //For testing
        // botname.transform.SetSiblingIndex(0); //This will set the position of the name image, just need to give it a smooth animation


        for (int i = 0; i < word.Length; i++)
        {
            if (word.Contains(letter))
            {
                Debug.Log("Guessed Correct by: " + bot.Name + " Word: " + letter);

                SetRank(bot);


                // MoveBotToTop(bot); // if the guess is correct
            }
        }
        return;
    }

    //Also check if the player or bot completes their game, then it is their i.e. the rank

    void BotFinished(BotPlayer bot = null)
    {
        // Debug.Log(bot.Name + " Finished");

        Debug.Log(bot != null ? bot.Name + " Finished" : "Player Finished");

        if (bot != null)
        {
            // AnimateLeaderboard(bot);

            int botIndex = int.Parse(bot.Name.Split('_')[1]) - 1;
            //  RectTransform botRect = botUI[botIndex];


            botUI[botIndex].SetSiblingIndex(occuppiedRank);

            Debug.Log(bot.Name + " Occuppied Rank " + occuppiedRank);

            occuppiedRank++;

        }

        //we can add the win panel here
        else
        {

            StopAllCoroutines();
            // AnimateLeaderboard();

            botUI[5].SetSiblingIndex(occuppiedRank);

            Debug.Log("Player Occuppied Rank " + occuppiedRank);

            occuppiedRank++;

            CompetitionWinner_Panel.SetActive(true);

            CompetitionWinner_Name.text = "You";

            CompetitionPanel(true); //Will perform the fill image animation


          //  foreach (BotPlayer gamebot in bots)
          //  {
             //  StopAllCoroutines();
          //  }



            //    Invoke("DelayStop", 2f); //ADDED
        }

        if (occuppiedRank == 5) //you can change this accordingly when do you want to end the game
        {
            StopAllCoroutines();

            CompetitionWinner_Panel.SetActive(true);

          // TextMeshProUGUI winner = RankPanel_Parent.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
           TextMeshProUGUI winner = RankPanel_Parent.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();

            //CompetitionWinner_Name.text = winner.text;
            CompetitionWinner_Name.text = bot.Name;

            CompetitionPanel(false);

            // Invoke("DelayStop", 2f); //ADDED


        }
    }

    //The player pref is increasing twice in competition mode

    void CompetitionPanel(bool winState) //change it to bool afterwards
    {
        if (winState)
        {
            level++;

            PlayerPrefs.SetFloat("level", PlayerPrefs.GetFloat("level") + 1);

            CompetitionFill_image_Level.fillAmount = 0f;

            sequence?.Kill(); // kill previous sequence if exists
            sequence = DOTween.Sequence();

            //Need to check whether if the player has lost one match 
            //then wins the next match so the bar can fill accordingly half

            //if (level % 1 == 0.5)
            //{
            //    fillImage.fillAmount = 0.5f;
            //}

            // Fill animation
            sequence.Append(
                CompetitionFill_image_Level.DOFillAmount(1f, fillDuration).SetEase(Ease.OutCubic)
            );

            // Bounce the fill bar
            sequence.Append(
                CompetitionFill_image_Level.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );


            // Change level text after fill is complete
            sequence.AppendCallback(() =>
            {
                //  levelText.text = "Level " + level.ToString();
                Competition_text_level.text = "Level " + PlayerPrefs.GetFloat("level").ToString();
            });

            // Bounce the level text
            sequence.Append(
                Competition_text_level.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Small delay then reset
            sequence.AppendInterval(resetDelay);
            sequence.AppendCallback(() => CompetitionFill_image_Level.fillAmount = 0f);

            // Reset scale (optional)
            sequence.AppendCallback(() =>
            {
                CompetitionFill_image_Level.transform.localScale = Vector3.one;
                Competition_text_level.transform.localScale = Vector3.one;
            });

        }

        //If the player loses the competition
        else
        {
            // level++;
            PlayerPrefs.SetFloat("level", PlayerPrefs.GetFloat("level") + 0.5f);
            // levelText2.text = "Level " + level.ToString();
            Competition_text_level.text = "Level " + PlayerPrefs.GetFloat("level");

            CompetitionFill_image_Level.fillAmount = 0f;

            sequence?.Kill(); // kill previous sequence if exists
            sequence = DOTween.Sequence();

            // Fill animation
            sequence.Append(
                CompetitionFill_image_Level.DOFillAmount(0.5f, fillDuration2).SetEase(Ease.OutCubic)
            );

            // Bounce the fill bar
            sequence.Append(
                CompetitionFill_image_Level.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Change level text after fill is complete
            /* sequence.AppendCallback(() =>
             {
                // level++;

                 levelText2.text = "Level " + level.ToString();
             });*/

            // Bounce the level text
            sequence.Append(
                Competition_text_level.transform.DOPunchScale(Vector3.one * bounceStrength, bounceDuration, 8, 0.8f)
            );

            // Small delay then reset
            // sequence.AppendInterval(resetDelay);
            // sequence.AppendCallback(() => fillImage2.fillAmount = 0f);

            // Reset scale (optional)
            sequence.AppendCallback(() =>
            {
                CompetitionFill_image_Level.transform.localScale = Vector3.one;
                Competition_text_level.transform.localScale = Vector3.one;
            });

            // Loop if needed
            // if (loop)
            //   sequence.SetLoops(-1, LoopType.Restart);
        }
    }


    void DelayStop()
    {
        Time.timeScale = 0; //ADDED
    }

    void SetRank(BotPlayer bot = null)
    {
        if (bot == null)
        {
            // RectTransform playerRect = botUI[5];

            botUI[5].SetSiblingIndex(occuppiedRank); //changed from 0 to the variable
        }

        else
        {
            int botIndex = int.Parse(bot.Name.Split('_')[1]) - 1;
            //  RectTransform botRect = botUI[botIndex];


            botUI[botIndex].SetSiblingIndex(occuppiedRank); //changed from 0 to the variable

        }
    }

    //Works accurately
    void SetInitialRanking()
    {
        botUI[0].SetSiblingIndex(4);
        botUI[1].SetSiblingIndex(3);
        botUI[2].SetSiblingIndex(2);
        botUI[3].SetSiblingIndex(1);
        botUI[4].SetSiblingIndex(0);
        botUI[5].SetSiblingIndex(5);
    }

    //Assign it to the Round Restart button
    public void RestartCompetition()
    {
        //Disable the winner panel - DONE
        //Ranking would be set to default - DONE
        //Occuppied rank would be set to 0 - DONE
        //Creation of bots again (by calling the startCompetition)
        //Generation of the word 
        //Take help from the Restart round function

        Debug.Log("Journey Mode: " + JourneyMode);
        Debug.Log("Competition Mode " + CompetitionMode);

        CompetitionWinner_Panel.SetActive(false);

        SetInitialRanking();
        occuppiedRank = 0;

        StartCompetition();

        JourneyMode = false;
        CompetitionMode = true;

    }
}

[System.Serializable]
public class Category
{
    public string name;
    public string[] words;
}

[System.Serializable]
public class WordCollection
{
    public Category[] categories;
}