using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    // Start is called before the first frame update
    void Start()
    {
        InitializeButtons();
        InitializeGame();
    }

    private void InitializeButtons()
    {
        for (int i = 65; i <= 90; i++)
        {
            CreateButton(i);
        }

    }

    private void InitializeGame()
    {
        //reset data back to original state
        incorrectGuesses = 0;
        correctGuesses = 0;
        foreach(Button child in keyboardContainer.GetComponentsInChildren<Button>())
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

    private void CreateButton( int i)
    {
        GameObject temp = Instantiate(letterButton, keyboardContainer.transform);
        temp.GetComponentInChildren<TextMeshProUGUI>().text = ((char)i).ToString(); //Returning the integer value into ASCII

        Button btn = temp.GetComponent<Button>();
       // btn.GetComponent<Image>().color = Color.white;

        temp.GetComponent<Button>().onClick.AddListener(delegate { CheckLetter(((char)i).ToString(), btn); });
    }


    private string generateWord()
    {
        string[] wordList = possibleWord.text.Split('\n');
        string line = wordList[(Random.Range(0, wordList.Length-1))];
        return line.Substring(0, line.Length - 1);
    }

    private void CheckLetter(string inputLetter, Button clickedButton)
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
            HangmanStages[incorrectGuesses - 1].SetActive(true);
            clickedButton.GetComponent<Image>().color = Color.red;
        }
        CheckOutcome();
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

            Invoke("InitializeGame", 1f); //wait 3 sec
        }

        if (incorrectGuesses == HangmanStages.Length) //lose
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
