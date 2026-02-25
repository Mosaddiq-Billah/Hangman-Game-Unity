using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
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

    private int healthremaining;

    //coin Manager
    [SerializeField] TextMeshProUGUI coinsText;
    [SerializeField] int coinsValue;

    //Hint Manager
    [SerializeField] Button hintButton;
    [SerializeField] int hintCost = 200;



    [SerializeField] Button[] btns;

    // Start is called before the first frame update
    void Start()
    {
        InitializeButtons();
        InitializeGame();

        hintButton.onClick.AddListener(UseHint);
    }

    public void UseHint()
    {
        if (coinsValue < hintCost)
        {
            Debug.Log("Less coins");
            return;
        }

        coinsValue -= hintCost;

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

    private void InitializeButtons()
    {
        /*for (int i = 65; i <= 90; i++)
        {
            CreateButton(i);
        }*/


        for (int i = 0; i < btns.Length; i++)
        {
            Button temp = btns[i];
            char letter = (char)(65 + i); // 'A' = 65

            temp.GetComponentInChildren<TextMeshProUGUI>().text = letter.ToString();
            temp.onClick.RemoveAllListeners(); // clean old listeners
            temp.onClick.AddListener(() => CheckLetter(letter.ToString(), temp));
        }

    }

    private void InitializeGame()
    {
        coinsText.text = coinsValue.ToString();

        //reset data back to original state
        incorrectGuesses = 0;
        correctGuesses = 0;
       
        healthremaining = 3;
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
        incorrectGuesses = 0;
        correctGuesses = 0;

        ResetKeyboard();
        ClearWord();
        ResetStages();

        StartNewWord();

        coinsText.text = coinsValue.ToString();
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

            healthremaining--;
            UpdateHealthUI();

            HangmanStages[incorrectGuesses - 1].SetActive(true);
            clickedButton.GetComponent<Image>().color = Color.red;

          //  healthremaining--;

        }
        CheckOutcome();
    }


    //Extra for manual button
    public void CheckLetter1(string inputLetter)
    {
        bool letterInWord = false;

        for (int i = 0; i < word.Length; i++)
        {
            if (inputLetter == word[i].ToString())
            {
                letterInWord = true;
                correctGuesses++;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter; //checks which letter has been got correct //Representing the letter which has been correctly guessed
              //  clickedButton.GetComponent<Image>().color = Color.green;
            }
        }
        if (letterInWord == false)
        {
            incorrectGuesses++;

            healthremaining--;
            UpdateHealthUI();

            HangmanStages[incorrectGuesses - 1].SetActive(true);
          //  clickedButton.GetComponent<Image>().color = Color.red;

            //  healthremaining--;

        }
        CheckOutcome();
    }

    void ButtonColor(string inputLetter)
    {
        for (int i = 0; i < word.Length; i++)
        {
            if (inputLetter == word[i].ToString())
            {

            }

            else
            {

            }
        }
    }

    public void TurnGreen(Button btn)
    {
        btn.GetComponent<Image>().color = Color.green;
    }




    private void UpdateHealthUI()
    {
        /*for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].enabled = i < healthremaining;
        }*/

        healthNumberTxt.text = "x" + healthremaining.ToString();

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
            Invoke("StartNewRound", 1f); //wait 3 sec
        }

        if (incorrectGuesses == HangmanStages.Length || healthremaining == 0) //lose
        {
            for (int i = 0; i < word.Length; i++)
            {
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.red;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = word[i].ToString();
                //  letters[i].color = Color.green;
            }
            Invoke("InitializeGame", 1f); //wait 3 sec
        }
    }

}
