using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] GameObject wordContainer;
    [SerializeField] GameObject keyboardContainer;
    [SerializeField] GameObject letterContainer;
    [SerializeField] GameObject[] HangmanStages;
    [SerializeField] GameObject letterButton;
    [SerializeField] TextAsset possibleWord;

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

    private void Awake()
    {
        instance = this;
    }


    // Start is called before the first frame update
    void Start()
    {
        // InitializeButtons();

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].gameObject.SetActive(false);
        }

        wordContainer.SetActive(false);

        hintButton.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(false);
        coinBar.gameObject.SetActive(false);
        Healthbar.gameObject.SetActive(false);
        Hintbar.gameObject.SetActive(false);


            InitializeGame();

        hintButton.onClick.AddListener(UseHint);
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

        coinsText.text = coinsValue.ToString();
        CheckOutcome();
    }


    //The Screen Parent is blocking the buttons to be pressed.
    public void ShowBeginScreen()
    {
        ParentScreen.SetActive(true);

        ParentScreen.transform.GetChild(0).gameObject.SetActive(true);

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

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].gameObject.SetActive(true);

            Button temp = btns[i];
            char letter = (char)(65 + i); // 'A' = 65

            temp.GetComponentInChildren<TextMeshProUGUI>().text = letter.ToString();
            temp.onClick.RemoveAllListeners(); // clean old listeners
            temp.onClick.AddListener(() => CheckLetter(letter.ToString(), temp));
        }

    }

    public void InitializeGame()
    {
        coinsText.text = coinsValue.ToString();

        //reset data back to original state
        incorrectGuesses = 0;
        correctGuesses = 0;
       
        /*if (healthremaining == 0)
        {
            healthremaining = 3;
        }*/


        UpdateHealthUI();

        coinsValue = 1000;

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

        foreach (GameObject stage in HangmanStages)
        {
            stage.SetActive(false);
        }

        //generate new word
        word = generateWord().ToUpper();
        foreach (char letter in word)
        {
            var temp = Instantiate(letterContainer, wordContainer.transform);
        }
    }
    /// //////////////////////////////////////////////////////////////////////////////
    private void StartNewRound()
    {
        ParentScreen.SetActive(false);

        incorrectGuesses = 0;
        correctGuesses = 0;

        ResetKeyboard();
        ClearWord();
        ResetStages();

        StartNewWord();

        coinsText.text = coinsValue.ToString();
    }

    public void Restart()
    {
        Invoke("RoundRestart", 2f);
    }

    public void RoundRestart()
    {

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

        coinsText.text = coinsValue.ToString();

        StartSameWord();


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
        foreach (GameObject stage in HangmanStages)
            stage.SetActive(false);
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
        string[] wordList = possibleWord.text.Split('\n');
        string line = wordList[(Random.Range(0, wordList.Length-1))];
        return line.Substring(0, line.Length - 1);
    }

    public void CheckLetter(string inputLetter, Button clickedButton)
    {
        bool letterInWord = false;

        for (int i = 0; i < word.Length; i++)
        {
            if(inputLetter == word[i].ToString())
            {
                letterInWord = true;
                correctGuesses++;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter; //checks which letter has been got correct //Representing the letter which has been correctly guessed
                clickedButton.GetComponent<Image>().color = Color.green;
            }
        }
        if (letterInWord == false)
        {
            incorrectGuesses++;

          //  healthremaining--;
          //  UpdateHealthUI();

            HangmanStages[incorrectGuesses - 1].SetActive(true);

            CharacterAnimManager.Instance.StartAnimation(incorrectGuesses-1);

            clickedButton.GetComponent<Image>().color = Color.red;

         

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

    private void CheckOutcome()
    {
       // TextMeshProUGUI[] letters = wordContainer.GetComponentsInChildren<TextMeshProUGUI>();

        if (correctGuesses == word.Length) //win
        {
            for (int i =0; i < word.Length; i++)
            {
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.green;
              //  letters[i].color = Color.green;
            }

            coinsValue += 500;

            //  Invoke("InitializeGame", 1f); //wait 3 sec
            Debug.Log("Win");

            ParentScreen.SetActive(true);
            SuccessScreen.SetActive(true);

            Invoke("StartNewRound", 2f); //wait 6 sec
        }

      //  if (incorrectGuesses == HangmanStages.Length || healthremaining == 0) //lose
        if (incorrectGuesses == HangmanStages.Length) //lose
        {
            healthremaining--;
            UpdateHealthUI();

            for (int i = 0; i < word.Length; i++)
            {
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.red;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = word[i].ToString();
                //  letters[i].color = Color.green;
            }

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
        remaininghints++;
        UpdateHintUI();

        //Also update the Coins text;

        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(1).gameObject.SetActive(false);
    }
    
    public void LoadMenu()
    {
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
        healthremaining += 3;
        UpdateHealthUI();
        ParentPanel.SetActive(false);
        ParentPanel.transform.GetChild(2).gameObject.SetActive(false);

        RoundRestart();
    }

}
