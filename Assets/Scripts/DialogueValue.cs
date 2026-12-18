using UnityEngine;

public class DialogueValue : MonoBehaviour
{
    [SerializeField] DialogueManager dialogueManager;
    [SerializeField] int dialogueNumber;
    [SerializeField] Vector2 dialoguePosition;

    private void Start()
    {
        dialogueManager = FindFirstObjectByType<DialogueManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            dialogueManager.StartDialogue(dialogueNumber, dialoguePosition);
        }
    }
}
