using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class DialogueChoice
{
    public string choiceText;      // What the button says (e.g., "Yes", "No")
    public int nextDialogueID;     // The ID to trigger if this is clicked
}

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [Header("Metadata")]
    public string dialogueName;
    public int dialogueID;

    [Header("Content")]
    public List<DialogueLine> lines;

    [Header("Choices (Leave empty for linear dialogue)")]
    public List<DialogueChoice> choices; 
}

[System.Serializable]
public class DialogueLine
{
    public string author;
    public Sprite authorPortrait; // The new image field
    [TextArea(3, 10)]
    public string mainText;
}