using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardManager : MonoBehaviour
{
    public TMP_InputField inputField;

   // public void AddLetter(string letter)
    public void AddLetter(Button btn)
    {
        // inputField.text += letter;

        TextMeshProUGUI letter = btn.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        inputField.text += letter.text;
    }

    public void Backspace()
    {
        if (inputField.text.Length > 0)
        {
            inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
        }
    }

    public void Space()
    {
        inputField.text += " ";
    }

    public void ClearText()
    {
        inputField.text = "";
    }
}
