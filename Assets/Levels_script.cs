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


    public Dictionary<int, string> Level = new Dictionary<int, string>()
    {
        {1, "Tech"},
        {2, "Animals"},
        {3, "Cars"},
        {4, "Fruits"},
        {5, "Countries"},
        {6, "Sports" },
        {7, "Food" },
        {8, "Personalities" },
        {9, "Professions" },
        {10, "Body Parts" },
        {11, "Holidays"},
        {12, "Books" },
        {13, "Movies Genre" },
        {14, "Abstract" }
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

    void CheckLevels() //check in python if this represents tuple
    {
        foreach (GameObject btnGameObject in TotallevelBtns)
        {
            btnGameObject.gameObject.GetComponent<Button>().interactable = false;
        }

        for (int i = 0; i < unlockedLevels; i++)
        {
            TotallevelBtns[i].GetComponent<Button>().interactable = true;
        }
    }
    
    //Assigned to the level button
    public void LevelType(int level)
    {
        JourneyMode = true;

        string category = Level[level];
        PlayerPrefs.SetString("SelectedCategory", category);



        SceneManager.LoadScene("MainGame");


        PlayerPrefs.SetInt("SelectedLevel", level);   // store clicked level
        PlayerPrefs.SetInt("JourneyMode", 1);
    }

}
