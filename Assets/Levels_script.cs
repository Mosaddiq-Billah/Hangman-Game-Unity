using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Levels_script : MonoBehaviour
{
    public GameObject[] TotallevelBtns; //Assigning all the Level Buttons to it
    public int unlockedLevels;

    public static bool JourneyMode;

  //  [SerializeField] GameObject[] Stars;


    public Dictionary<int, string> Level = new Dictionary<int, string>()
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

    public static Levels_script instance;

    private void Awake()
    {
        instance = this;
    }


    // Start is called before the first frame update
    void Start()
    {

        JourneyMode = false;

        if (!PlayerPrefs.HasKey("UnlockedLevel"))
        {
            PlayerPrefs.SetInt("UnlockedLevel", 1);

            unlockedLevels = PlayerPrefs.GetInt("UnlockedLevel");
        }


        if (!PlayerPrefs.HasKey("JourneyMode"))
        {
            PlayerPrefs.SetInt("JourneyMode", 0);
        }

        if(!PlayerPrefs.HasKey("SelectedLevel")){
            
            PlayerPrefs.SetInt("SelectedLevel", 0);
        }

        if (!PlayerPrefs.HasKey("SelectedCategory"))
        {
            PlayerPrefs.SetString("SelectedCategory", Level[1]); //Level 1 - Tech
        }

        else
        {
            unlockedLevels = PlayerPrefs.GetInt("UnlockedLevel");
            PlayerPrefs.GetInt("SelectedCategory");
        }



        CheckLevels();       
    }

    void CheckLevels()
    {
        foreach (GameObject btnGameObject in TotallevelBtns)
        {
            btnGameObject.gameObject.GetComponent<Button>().interactable = false;
        }

        

        for (int i = 0; i < unlockedLevels; i++)
        {
            TotallevelBtns[i].GetComponent<Button>().interactable = true;

            int stars = PlayerPrefs.GetInt("LevelStars_" + (i+1), 0);

            // Reset all stars first
            for (int j = 0; j < 3; j++)
            {
               // TotallevelBtns[i].transform.GetChild(j + 1).gameObject.SetActive(false);
                TotallevelBtns[i].transform.GetChild(j + 1).gameObject.GetComponent<Button>().interactable = false;
            }

            for (int j = 0; j < stars; j++)
            {
               // TotallevelBtns[i].transform.GetChild(j+1).gameObject.SetActive(true);
                TotallevelBtns[i].transform.GetChild(j+1).GetComponent<Button>().interactable = true;
            }

            
        }
    }
    
    //Assigned to the level button
    public void LevelType(int level)
    {
        JourneyMode = true;

        GameManager.JourneyMode = true;

        string category = Level[level];
        PlayerPrefs.SetString("SelectedCategory", category);



        


        PlayerPrefs.SetInt("SelectedLevel", level);   // store clicked level
        PlayerPrefs.SetInt("JourneyMode", 1);
      //  PlayerPrefs.GetInt("competition", 1);

        PlayerPrefs.SetInt("ThemeSelected", Random.Range(0, 2));


        


        SceneManager.LoadScene("MainGame");



    }

}
