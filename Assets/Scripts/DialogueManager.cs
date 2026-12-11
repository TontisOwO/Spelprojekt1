using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

internal enum Ownership
{
    Scene,
    Octave,
    Unknown,
    Thaddeus,
}

public class DialogueManager : MonoBehaviour
{
    public bool inDialogue;
    [SerializeField] private Dialogue[] dialogues;
    [SerializeField] TextMeshProUGUI textBox;
    MovementScript Player;
    public int currentDialogue;
    [SerializeField] int currentSubDialogue;

    InputAction dialogueSwitchInput;

    void Start()
    {
        Player = FindFirstObjectByType<MovementScript>();
        dialogueSwitchInput = InputSystem.actions.FindAction("Next");
    }

    void Update()
    {
        if (inDialogue)
        {
            if (!dialogues[currentDialogue].complete)
            {
                if (dialogues[currentDialogue].DialogueLines[currentSubDialogue].ownedBy == Ownership.Unknown)
                {
                    textBox.text = $"???: {dialogues[currentDialogue].DialogueLines[currentSubDialogue].DialogueLine}";
                }
                else if (dialogues[currentDialogue].DialogueLines[currentSubDialogue].ownedBy == Ownership.Scene)
                {
                    textBox.text = $"{dialogues[currentDialogue].DialogueLines[currentSubDialogue].DialogueLine}";
                }
                else
                {
                    textBox.text = $"{dialogues[currentDialogue].DialogueLines[currentSubDialogue].ownedBy}: {dialogues[currentDialogue].DialogueLines[currentSubDialogue].DialogueLine}";
                }
            }
            else
            {
                if (dialogues[currentDialogue].DialogueLines[currentSubDialogue].ownedBy == Ownership.Unknown)
                {
                    textBox.text = $"???: {dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].DialogueLine}";
                }
                else if (dialogues[currentDialogue].DialogueLines[currentSubDialogue].ownedBy == Ownership.Unknown)
                {
                    textBox.text = $"{dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].DialogueLine}";
                }
                else
                {
                    textBox.text = $"{dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].ownedBy}: {dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].DialogueLine}";
                }
            }
            if (dialogueSwitchInput.WasPressedThisFrame())
            {
                currentSubDialogue++;
                if (currentSubDialogue >= dialogues[currentDialogue].DialogueLines.Length)
                {
                    currentSubDialogue = 0;
                    dialogues[currentDialogue].complete = true;
                    textBox.text = "";
                    inDialogue = false;
                    Player.canMove = true;
                    Player.chargeJump.canMove = true;
                }
            }
        }
    }

    [Serializable] internal class Dialogue
    {
        public bool doing;
        public bool complete;
        public OwnedString[] DialogueLines;
        public OwnedString[] shortDialogueLines;
    }

    [Serializable] internal class OwnedString
    {
        public string DialogueLine;
        public Ownership ownedBy;
    }
}
