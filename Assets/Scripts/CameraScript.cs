using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] GameObject player;

    [SerializeField] private float speed;
    Vector3 position;

    void FixedUpdate()
    {
        position = Vector2.Lerp(player.transform.position, transform.position, Mathf.Pow(0.5f, speed * 1f/30));
        position.z = -10;
        //position.x = 0;
        transform.position = position;
    }
}
