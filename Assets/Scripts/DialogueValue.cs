using UnityEngine;

public class DialogueValue : MonoBehaviour
{
    [SerializeField] DialogueManager dialogueManager;
    [SerializeField] int dialogueNumber;

    private void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            dialogueManager.StartDialogue(dialogueNumber);
        }
    }
}
