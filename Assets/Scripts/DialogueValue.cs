using UnityEngine;

public class DialogueValue : MonoBehaviour
{
    DialogueManager dialogueManager;
    [SerializeField] int value;

    private void Start()
    {
        dialogueManager = FindFirstObjectByType<DialogueManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            MovementScript player = collision.GetComponent<MovementScript>();
            player.canMove = false;
            player.chargeJump.canMove = false;
            dialogueManager.inDialogue = true;
            dialogueManager.currentDialogue = value;
        }
    }
}
