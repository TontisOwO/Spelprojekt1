using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;



public class DialogueManager : MonoBehaviour
{
    public bool inDialogue;
    [SerializeField] private Dialogue[] dialogues;
    [SerializeField] TextMeshProUGUI textBox;
    MovementScript Player;
    public int currentDialogue;
    [SerializeField] int currentSubDialogue;
    bool stopDialogue;

    InputAction dialogueSwitchInput;

    void Start()
    {
        Player = FindFirstObjectByType<MovementScript>();
        dialogueSwitchInput = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        if (inDialogue)
        {
            if (stopDialogue == false)
            {
                if (!dialogues[currentDialogue].complete)
                {
                    if (dialogues[currentDialogue].dialogueLines[currentSubDialogue].ownedBy == Ownership.Unknown)
                    {
                        textBox.text = $"???: {dialogues[currentDialogue].dialogueLines[currentSubDialogue].dialogueLine}";
                    }
                    else if (dialogues[currentDialogue].dialogueLines[currentSubDialogue].ownedBy == Ownership.Scene)
                    {
                        textBox.text = $"{dialogues[currentDialogue].dialogueLines[currentSubDialogue].dialogueLine}";
                    }
                    else
                    {
                        textBox.text = $"{dialogues[currentDialogue].dialogueLines[currentSubDialogue].ownedBy}: {dialogues[currentDialogue].dialogueLines[currentSubDialogue].dialogueLine}";
                    }
                }
                else
                {
                    if (dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].ownedBy == Ownership.Unknown)
                    {
                        textBox.text = $"???: {dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].dialogueLine}";
                    }
                    else if (dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].ownedBy == Ownership.Scene)
                    {
                        textBox.text = $"{dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].dialogueLine}";
                    }
                    else
                    {
                        textBox.text = $"{dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].ownedBy}: {dialogues[currentDialogue].shortDialogueLines[currentSubDialogue].dialogueLine}";
                    }
                }
            }
            if (dialogueSwitchInput.WasPressedThisFrame())
            {
                currentSubDialogue++;
                if (!dialogues[currentDialogue].complete)
                {
                    if (currentSubDialogue >= dialogues[currentDialogue].dialogueLines.Length)
                    {
                        currentSubDialogue = 0;
                        dialogues[currentDialogue].complete = true;
                        
                        stopDialogue = true;
                    }
                }
                else if (currentSubDialogue >= dialogues[currentDialogue].shortDialogueLines.Length)
                {
                    currentSubDialogue = 0;

                    stopDialogue = true;
                }
            }
            if (stopDialogue && dialogueSwitchInput.WasReleasedThisFrame())
            {
                currentSubDialogue = 0;

                textBox.text = "";

                inDialogue = false;
                Player.canMove = true;
                Player.chargeJump.canMove = true;
                stopDialogue = false;
            }
        }
    }
    public void StartDialogue(int dialogueNumber, Vector2 diaolguePosition)
    {
        Player.canMove = false;
        Player.chargeJump.canMove = false;
        inDialogue = true;
        currentDialogue = dialogueNumber;
        textBox.transform.position = diaolguePosition;
    }

    [Serializable] internal class Dialogue
    {
        [SerializeField] string dialogueName;
        public bool doing;
        public bool complete;
        public OwnedString[] dialogueLines;
        public OwnedString[] shortDialogueLines;
    }

    [Serializable] internal class OwnedString
    {
        public string dialogueLine;
        public Ownership ownedBy;
    }

    internal enum Ownership
    {
        Scene,
        Octave,
        Unknown,
        Thaddeus,
    }
}
