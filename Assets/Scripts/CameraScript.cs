using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] MovementScript player;
    [SerializeField] DialogueManager dialogueManager;
    [SerializeField] float maxHeight = 1000;
    [SerializeField] float minHeight = -1000;

    [SerializeField] private float speed;
    Vector3 position;

    void FixedUpdate()
    {
        position = Vector2.Lerp(player.CameraPoint, transform.position, Mathf.Pow(0.5f, speed * 1f/30));
        position.z = -10;
        position.x = 0;
        if (position.y > maxHeight)
        {
            position.y = maxHeight;
        }
        if (position.y < minHeight)
        {
            position.y = minHeight;
        }
        transform.position = position;
    }
}
