using UnityEngine;
using System.Collections;
using TMPro;

public class BotPlayer
{
    public string Name;
    public string Word; // The word they are solving
    public int CorrectGuesses;
    public int IncorrectGuesses;
    public float GuessSpeed; // Time between guesses
    public bool Finished;

    private string lettersGuessed = "";

    public BotPlayer(string name, string word, float guessSpeed)
    {
        Debug.Log(name + " created");

        Name = name;
        Word = word;
        GuessSpeed = guessSpeed;
        CorrectGuesses = 0;
        IncorrectGuesses = 0;
        Finished = false;
    }

    /*  public IEnumerator SolveWord(System.Action<string> onLetterGuessed, System.Action onFinish)
      {
          Debug.Log("Bot created");

          while (!Finished)
          {
              yield return new WaitForSeconds(Random.Range(GuessSpeed * 0.5f, GuessSpeed * 1.5f));

              // Pick a random letter not guessed yet
              char letter = (char)Random.Range(65, 91); // 'A' to 'Z'
              while (lettersGuessed.Contains(letter.ToString()))
                  letter = (char)Random.Range(65, 91);

              lettersGuessed += letter;

              // Notify GameManager
              onLetterGuessed?.Invoke(letter.ToString());

              // Check if letter is correct
              int count = 0;
              foreach (char c in Word)
              {
                  if (c.ToString() == letter.ToString())
                      count++;
              }

              if (count > 0)
                  CorrectGuesses += count;
              else
                  IncorrectGuesses++;

              // Check finish
              if (CorrectGuesses >= Word.Length || IncorrectGuesses >= GameManager.instance.HangmanStages.Length)
              {
                  Finished = true;
                //  Debug.Log("Bot finished with " + Word);
                  onFinish?.Invoke();


              }
          }
      }*/


    private string letterFrequency = "ETAOINSHRDLCUMWFGYPBVKJXQZ";

    public IEnumerator SolveWord(System.Action<string> onLetterGuessed, System.Action onFinish)
    {
        Debug.Log("Bot starting");

        while (!Finished)
        {
            int time = Random.Range(5, 15); //Will print the thing
            Debug.Log("Time being taken by " + Name + " " + time);

           // yield return new WaitForSeconds(Random.Range(GuessSpeed * 2f, GuessSpeed * 4f));
            yield return new WaitForSeconds(time);

            // Pick most frequent unguessed letter
            char letter = '\0';
            foreach (char c in letterFrequency)
            {
                if (!lettersGuessed.Contains(c.ToString()))
                {
                    letter = c;
                    break;
                }
            }

            lettersGuessed += letter;

            onLetterGuessed?.Invoke(letter.ToString());

            int count = 0;
            foreach (char c in Word)
                if (c == letter)
                    count++;

            if (count > 0)
                CorrectGuesses += count;
            else
                IncorrectGuesses++;

            if (CorrectGuesses >= Word.Length || IncorrectGuesses >= GameManager.instance.HangmanStages.Length)
            {
                Finished = true;
                onFinish?.Invoke();
            }
        }
    }
}