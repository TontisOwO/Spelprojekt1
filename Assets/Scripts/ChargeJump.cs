using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ChargeJump : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private MovementScript movementScript;
    [SerializeField] private Slider slider;
    [SerializeField] private Rigidbody2D myRigidbody;
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private float chargeJumpForce = 50;
    float sliderIncrement;

    private float BeatLength;
    private int facing;

    //Remove when proper sprites are implemented
    //[SerializeField] public GameObject eyes;
    //  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BeatLength = 60 / gameManager.BPM;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.shiftKey.wasReleasedThisFrame)
        {
            movementScript.canMove = true;
            if (slider.value > 0.85f)
            {
                myRigidbody.linearVelocityY = chargeJumpForce;
                myRigidbody.linearVelocityX = chargeJumpForce * facing;
            }
            slider.value = 0;
            slider.gameObject.SetActive(false);
        }
        else if (Keyboard.current.shiftKey.isPressed && movementScript.onGround)
        {
            slider.gameObject.SetActive(true);
            movementScript.canMove = false;
            slider.value += (Time.deltaTime / BeatLength);
            if (Keyboard.current.aKey.isPressed && !Keyboard.current.dKey.isPressed)
            {
                anim.CrossFade("chargeSide", 0);
                visual.flipX = false;
                facing = -1;
                //eyes.transform.position = new Vector2(transform.position.x - 0.4f, transform.position.y);
            }
            else if (Keyboard.current.dKey.isPressed && !Keyboard.current.aKey.isPressed)
            {
                anim.CrossFade("chargeSide", 0);
                visual.flipX = true;
                facing = 1;
                //eyes.transform.position = new Vector2(transform.position.x + 0.4f, transform.position.y);
            }
            else
            {
                anim.CrossFade("chargeUp", 0);
                facing = 0;
                //eyes.transform.position = transform.position;
            }
        }
        if (!movementScript.onGround)
        {
            slider.gameObject.SetActive(false);
            slider.value = 0;
        }
    }
}
