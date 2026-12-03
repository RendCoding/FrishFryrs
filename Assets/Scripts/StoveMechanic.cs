using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class StoveMechanic : MonoBehaviour
{
    [Header("Active")]
    public bool StoveMechanicActive = false;

    [Header("List Settings")]
    public KeyCode[] inputs;

    public string[] letters = { "F", "G", "V", "U", "N", "O", "R", "W"};

    public List<string> selectedLetters = new List<string>();

    private int currentLetterIndex = 0;

    [Header("Ui Settings")]
    public TMP_Text[] buttonTexts;
    public TMP_Text StoveTimerText;

    public GameObject StoveMechanicCanvas;
    public GameObject StoveMechanicObjects;

    [Header("Game Settings")]
    public float timeLimit = 5f;
    public bool FailedGame = false;


    void Start()
    {
    //     if (!StoveMechanicActive)
    //         return;

    //     foreach (TMP_Text button in buttonTexts)
    //     {
    //         button.gameObject.SetActive(true);
    //     }

    //     List<string> availableLetters = new List<string>(letters);
        
    //     for (int i = 1; i < 5; i++)
    //     {
    //         int randomButton = Random.Range(0, availableLetters.Count);
    //         selectedLetters.Add(availableLetters[randomButton]);
    //         Debug.Log(availableLetters[randomButton]);
    //         availableLetters.RemoveAt(randomButton);
    //     }
    //    for (int i = 0; i < selectedLetters.Count; i++)
    //    {
    //     buttonTexts[i].text = selectedLetters[i];
    //    }
    }

    void Update()
    {
        if (!StoveMechanicActive)
            return;

        foreach (KeyCode key in inputs)
        {
            TMP_Text button = null;

            for (int j = 0; j < buttonTexts.Length; j++)
            {
                if (buttonTexts[j].text == key.ToString())
                {
                    button = buttonTexts[j];
                    break;
                }
            }

            if (button != null)
            {
                if (Input.GetKey(key))
                    button.color = Color.green;

                if (Input.GetKeyUp(key))
                    button.color = Color.white;
            }
        }

        if (Input.anyKeyDown)
        {
            bool correctKeyPressed = false;

            foreach (KeyCode pressedKey in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(pressedKey))
                {
                    if (currentLetterIndex < selectedLetters.Count &&
                        pressedKey.ToString() == selectedLetters[currentLetterIndex])
                    {
                        Debug.Log("Correct");
                        currentLetterIndex++;
                        correctKeyPressed = true;
                    }

                    break;
                }
            }

            if (!correctKeyPressed)
            {
                Debug.Log("Wrong Button");
                FailedGame = true;
            }

            if (currentLetterIndex >= selectedLetters.Count)
            {
                Debug.Log("Stove done");
                StoveMechanicActive = false;

                foreach (TMP_Text text in buttonTexts)
                    text.gameObject.SetActive(false);

                return;
            }
        }

        if (FailedGame)
        {
            Debug.Log("Stove failed");
            ResetStove();
            return;
        }

        if (timeLimit > 0f)
        {
            timeLimit -= Time.deltaTime;

            if (timeLimit <= 0f)
            {
                timeLimit = 0f;
                Debug.Log("Stove failed");
                ResetStove();
                return;
            }
        }

        if (StoveTimerText != null)
        {
            StoveTimerText.text = timeLimit.ToString("0.00");
        }
    }

    public void ResetStove()
    {
        currentLetterIndex = 0;
        selectedLetters.Clear();
        timeLimit = 5f;

        List<string> availableLetters = new List<string>(letters);

        for (int i = 1; i < 5; i++)
        {
            int randomButton = Random.Range(0, availableLetters.Count);
            selectedLetters.Add(availableLetters[randomButton]);
            availableLetters.RemoveAt(randomButton);
        }
        for (int i = 0; i < selectedLetters.Count; i++)
        {
            if (i < selectedLetters.Count)
            {
                buttonTexts[i].text = selectedLetters[i];
                buttonTexts[i].gameObject.SetActive(true);
            }

            buttonTexts[i].color = Color.white;
        }

        StoveMechanicActive = true;
        FailedGame = false;
    }

    public void SetStoveActive(bool active)
    {
        StoveMechanicActive = active;

        if (active)
        {
            currentLetterIndex = 0;
            selectedLetters.Clear();
            timeLimit = 5f;

            foreach (TMP_Text button in buttonTexts)
            {
                button.gameObject.SetActive(true);
                button.color = Color.white;
            }
            if (StoveTimerText != null)
                StoveTimerText.gameObject.SetActive(true);
            
            StoveMechanicCanvas.SetActive(true);
            StoveMechanicObjects.SetActive(true);

            List<string> availableLetters = new List<string>(letters);
            
            for (int i = 1; i < 5; i++)
            {
                int randomButton = Random.Range(0, availableLetters.Count);
                selectedLetters.Add(availableLetters[randomButton]);
                Debug.Log(availableLetters[randomButton]);
                availableLetters.RemoveAt(randomButton);
            }
            for (int i = 0; i < selectedLetters.Count; i++)
            {
                buttonTexts[i].text = selectedLetters[i];
            }
        }
        else
        {
            foreach (TMP_Text button in buttonTexts)
            {
                button.gameObject.SetActive(false);
                button.color = Color.white;
            }
            if (StoveTimerText != null)
                StoveTimerText.gameObject.SetActive(false);

            StoveMechanicCanvas.SetActive(false);
            StoveMechanicObjects.SetActive(false);
        }
    }
}


// F
// G
// V
// U
// N
// O
// R
// W