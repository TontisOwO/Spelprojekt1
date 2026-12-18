using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] private AudioSource chargeSound;
    [SerializeField] private float chargeJumpForce = 50;
    InputAction moveAction;
    InputAction chargeJumpAction;
    public bool canMove = true;

    float sliderIncrement;

    private float BeatLength;
    private int facing;

    bool release;
    float releaseTimer;

    //Remove when proper sprites are implemented
    //[SerializeField] public GameObject eyes;
    //  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BeatLength = 60 / gameManager.BPM;

        moveAction = InputSystem.actions.FindAction("Move");
        if (SceneManager.GetActiveScene().name == "Floor 1" || SceneManager.GetActiveScene().name == "Floor1_deco")
        {
            chargeJumpAction = InputSystem.actions.FindAction("Dev");
        }
        else
        {
            chargeJumpAction = InputSystem.actions.FindAction("ChargeJump");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            movementScript.chargeJumpIsPressed = chargeJumpAction.IsPressed();
            if (chargeJumpAction.WasReleasedThisFrame())
            {
                movementScript.canMove = true;
                if (slider.value > 0.85f)
                {
                    movementScript.doingChargeJump = true;
                    movementScript.dontDoCollision = true;
                    movementScript.grounded = false;
                    release = true;
                    myRigidbody.linearVelocityY = chargeJumpForce;
                    myRigidbody.linearVelocityX = chargeJumpForce * facing;
                }
                else
                {
                    chargeSound.Stop();
                }
                slider.value = 0;
                slider.gameObject.SetActive(false);
            }
            else if (chargeJumpAction.IsPressed() && movementScript.grounded)
            {
                if (slider.value == 0)
                {
                    chargeSound.Play();
                }
                slider.gameObject.SetActive(true);
                movementScript.canMove = false;
                slider.value += (Time.deltaTime / BeatLength);
                if (moveAction.ReadValue<Vector2>().x < 0)
                {
                    anim.CrossFade("chargeSide", 0);
                    visual.flipX = false;
                    facing = -1;
                    //eyes.transform.position = new Vector2(transform.position.x - 0.4f, transform.position.y);
                }
                else if (moveAction.ReadValue<Vector2>().x > 0)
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
        }
        
        if (!movementScript.grounded)
        {
            slider.gameObject.SetActive(false);
            slider.value = 0;
        }
        if (release)
        {
            releaseTimer += Time.deltaTime;
            if (releaseTimer > 0.1f)
            {
                release = false;
                releaseTimer = 0;
                movementScript.dontDoCollision = false;
            }
        }
    }
}
