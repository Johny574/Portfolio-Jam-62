using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI Components")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI authorText;
    public TextMeshProUGUI mainText;
    public Image authorImage;
    public Button nextButton;

    [Header("Choice Components")]
    public Transform choiceContainer;    // A Vertical Layout Group in your UI
    public GameObject choiceButtonPrefab; // A button prefab

    [Header("Data")]
    public List<DialogueData> allDialogues; 

    private Queue<DialogueLine> _linesQueue;
    private DialogueData _currentData; // Keep track of the current active data

    private void Awake()
    {
        if (Instance == null) Instance = this;
        _linesQueue = new Queue<DialogueLine>();
        dialoguePanel.SetActive(false);
        nextButton.onClick.AddListener(DisplayNextLine);
    }

    public void StartDialogue(int id)
    {
        _currentData = allDialogues.FirstOrDefault(d => d.dialogueID == id);

        if (_currentData == null) return;

        _linesQueue.Clear();
        foreach (DialogueLine line in _currentData.lines)
        {
            _linesQueue.Enqueue(line);
        }

        dialoguePanel.SetActive(true);
        ClearChoices(); // Remove any old buttons
        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        // 1. If there is more text, show it
        if (_linesQueue.Count > 0)
        {
            DialogueLine currentLine = _linesQueue.Dequeue();
            authorText.text = currentLine.author;
            mainText.text = currentLine.mainText;
            authorImage.sprite = currentLine.authorPortrait;
            authorImage.gameObject.SetActive(currentLine.authorPortrait != null);

            // 2. CHECK: Is this the VERY last line of text?
            if (_linesQueue.Count == 0)
            {
                // If there are choices, hide the Next button so they must pick a choice
                if (_currentData.choices != null && _currentData.choices.Count > 0)
                {
                    nextButton.gameObject.SetActive(false);
                    ShowChoices();
                }
            }
        }
        else
        {
            // No more lines and no choices? Just end.
            EndDialogue();
        }
    }

    private void ShowChoices()
    {
        ClearChoices(); // Safety clear

        foreach (DialogueChoice choice in _currentData.choices)
        {
            // Instantiate button
            GameObject btnObj = Instantiate(choiceButtonPrefab, choiceContainer);
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = choice.choiceText;
            
            // Add listener to the button
            Button btn = btnObj.GetComponent<Button>();
            btn.onClick.AddListener(() => OnChoiceSelected(choice.nextDialogueID));
        }
    }

    private void OnChoiceSelected(int nextID)
    {
        ClearChoices();
        nextButton.gameObject.SetActive(true); // Bring back the next button
        StartDialogue(nextID); // Loop back into the system with the new ID
    }

    private void ClearChoices()
    {
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        nextButton.gameObject.SetActive(true); // Ensure it's ready for next time
    }
}