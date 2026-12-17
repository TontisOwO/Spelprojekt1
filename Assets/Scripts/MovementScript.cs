using UnityEngine;
using UnityEngine.InputSystem;

public class MovementScript : MonoBehaviour
{
    float value;
    Rigidbody2D myRigidbody;
    // VILMER :S
    public ChargeJump chargeJump;
    //

    [Header("Collision")]

    [SerializeField] ContactFilter2D[] contactFilters = new ContactFilter2D[4];

    public bool onGround, onLeftWall, onRightWall;

    private float coyoteFramesGround, coyoteFramesLeftWall, coyoteFramesRightWall;
    [SerializeField] private float coyoteFrames = 0.1f;
    [SerializeField] private Collider2D theSlope;

    [Header("Movement")]

    public bool canMove;

    InputAction moveAction;

    [SerializeField] private float movementSpeed = 20, movementSpeedMax = 5, movementDeceleration = 40;

    [Header("Jumping")]


    [SerializeField] float jumpForce;
    [SerializeField] float jumpReduceMulti, jumpReduceBase;

    InputAction jumpAction;

    float jumpTime;
    [SerializeField] bool jumping;

    [SerializeField] bool pressingJump, stopJump;
    float releasedJump;
    [SerializeField] float inputBufferTime;
    [SerializeField] float jumpTimeMin;
    [SerializeField] float gravityScale;

    [Header("WallJumping")]

    [SerializeField] float wallJumpForceX = 6;
    [SerializeField] float wallJumpForceY = 6;
    [SerializeField] bool leaveLeftWall, leaveRightWall;
    [SerializeField] bool pressWallJump, canWallJump;

    [Header("ChargeJump")]

    public bool doingChargeJump;
    public bool dontDoCollision;
    public bool chargeJumpIsPressed;

    [Header("Look")]

    [SerializeField] float lookSwitch;
    float lookUpTimer, lookDownTimer;
    public Vector2 CameraPoint;
    [SerializeField] float lookAlteration;
    InputAction lookAction;

    [Header("Animation")]

    [SerializeField] Animator anim;
    [SerializeField] SpriteRenderer visual;
    public bool grounded;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] jumpSounds;
    private int jumpSound = 0;

    private void Awake()
    {
        for (int i = 0; i < 4; i++)
        {
            contactFilters[i].SetNormalAngle(90 * i - 45, 90 * i + 45);
            if (i == 1 || i == 3)
            {
                contactFilters[i].SetLayerMask(LayerMask.GetMask("Ground", "PureFloor"));
            }
            else
            {
                contactFilters[i].SetLayerMask(LayerMask.GetMask("Ground"));
            }
            contactFilters[i].useTriggers = false;
        }
        myRigidbody = GetComponent<Rigidbody2D>();
        // VILMER :}
        chargeJump = GetComponent<ChargeJump>();
        //
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        lookAction = InputSystem.actions.FindAction("Look");
    }

    void Update()
    {
        if (!onGround && myRigidbody.IsTouching(contactFilters[1]) && myRigidbody.linearVelocityY <= 0)
        {
            if (!( (moveAction.ReadValue<Vector2>().x < 0 && myRigidbody.linearVelocityX < 0) 
                || (moveAction.ReadValue<Vector2>().x > 0 && myRigidbody.linearVelocityX > 0)))
            {
                myRigidbody.linearVelocityX = 0;
            }
            leaveLeftWall = false;
            leaveRightWall = false;
        }

        InputHandling();
        if (!dontDoCollision)
        {
            CollisionHandling();
        }
        
        if (canMove)
        {
            MovementHandling();
        }
        // VILMER :U
        // This is mostly a copy of the deceleration code, but I didn't want to mess with your script too much so I'll leave making it into a proper function to you.
        else if (grounded)
        {
            if (myRigidbody.linearVelocityX > 0 + movementDeceleration * Time.deltaTime)
            {
                myRigidbody.linearVelocityX -= movementDeceleration * Time.deltaTime;
            }
            else if (myRigidbody.linearVelocityX < 0 - movementDeceleration * Time.deltaTime)
            {
                myRigidbody.linearVelocityX += movementDeceleration * Time.deltaTime;
            }
            else
            {
                myRigidbody.linearVelocityX = 0;
            }
        }
        //
        if (theSlope != null && myRigidbody.IsTouching(theSlope))
        {
            myRigidbody.gravityScale = 0;
        }
        else
        {
            myRigidbody.gravityScale = gravityScale;
        }
        JumpHandlingP2();
        SimpleAnimationHandling();

        Look();
    }

    private void SimpleAnimationHandling()
    {
        if (!(chargeJumpIsPressed && grounded))
        {
            if (myRigidbody.linearVelocityX < -1)
            {
                visual.flipX = false;
            }
            else if (myRigidbody.linearVelocityX > 1)
            {
                visual.flipX = true;
            }

            if (onLeftWall && !grounded)
            {
                visual.flipX = false;
                anim.CrossFade("wall", 0);
            }
            else if (onRightWall && !grounded)
            {
                visual.flipX = true;
                anim.CrossFade("wall", 0);
            }
            else if (grounded)
            {
                if (myRigidbody.linearVelocityX < -0.8f || myRigidbody.linearVelocityX > 0.8f)
                {
                    anim.CrossFade("walk", 0);
                }
                else
                {
                    anim.CrossFade("idle", 0);
                }
            }
            else
            {
                if (myRigidbody.linearVelocityY < -1)
                {
                    anim.CrossFade("down", 0);
                }
                else if (myRigidbody.linearVelocityY > 1)
                {
                    anim.CrossFade("up", 0);
                }
            }
        }
    }

    private void CollisionHandling()
    {
        if (myRigidbody.IsTouching(contactFilters[1]) && !jumping)
        {
            onGround = true;
            coyoteFramesGround = 0;
            
        }
        else if (coyoteFramesGround < coyoteFrames)
        {
            coyoteFramesGround += Time.deltaTime;
        }
        else
        {
            onGround = false;
        }

        grounded = myRigidbody.IsTouching(contactFilters[1]);

        if (grounded && myRigidbody.linearVelocityY <= 0)
        {
            doingChargeJump = false;
        }

        if (myRigidbody.IsTouching(contactFilters[0]) && coyoteFramesLeftWall >= coyoteFrames)
        {
            onLeftWall = true;
            coyoteFramesLeftWall = 0;
            doingChargeJump = false;
        }
        else if (coyoteFramesLeftWall < coyoteFrames)
        {
            coyoteFramesLeftWall += Time.deltaTime;
        }
        else
        {
            onLeftWall = false;
        }
        if (myRigidbody.IsTouching(contactFilters[2]) && coyoteFramesRightWall >= coyoteFrames)
        {
            onRightWall = true;
            coyoteFramesRightWall = 0;
            doingChargeJump = false;
        }
        else if (coyoteFramesRightWall < coyoteFrames)
        {
            coyoteFramesRightWall += Time.deltaTime;
        }
        else
        {
            onRightWall = false;
        }
        if (myRigidbody.IsTouching(contactFilters[3]))
        {
            stopJump = true;
            doingChargeJump = false;
        }

        if (onLeftWall)
        {
            leaveRightWall = false;
        }
        if (onRightWall)
        {
            leaveLeftWall = false;
        }
    }

    private void InputHandling()
    {
        if (jumpAction.WasPressedThisFrame())
        {
            jumping = false;
            canWallJump = true;
        }
        if (jumpAction.IsPressed())
        {
            pressingJump = true;
            releasedJump = 0;
        }
        else if (releasedJump < inputBufferTime && !onGround)
        {
            releasedJump += Time.deltaTime;
        }
        else
        {
            pressingJump = false;
        }
        if (!chargeJumpIsPressed && grounded /*&& moveAction.ReadValue<Vector2>().x == 0*/)
        {
            if (lookAction.ReadValue<float>() < 0)
            {
                lookDownTimer += Time.deltaTime;
            }
            else
            {
                lookDownTimer = 0;
            }
            if (lookAction.ReadValue<float>() > 0)
            {
                lookUpTimer += Time.deltaTime;
            }
            else
            {
                lookUpTimer = 0;
            }
        }
        else
        {
            lookDownTimer = 0;
            lookUpTimer = 0;
        }
    }

    private void MovementHandling()
    {
        WASDHandling();
        JumpHandling();
        WallJump();
    }

    private void WASDHandling()
    {

        if (moveAction.ReadValue<Vector2>().x < 0)
        {
            if (myRigidbody.linearVelocityX > -movementSpeedMax)
            {
                myRigidbody.linearVelocityX -= movementSpeed * Time.deltaTime;
            }
            // VILMER :P
            //else
            else if (myRigidbody.linearVelocityX < -movementSpeedMax && !leaveRightWall && !doingChargeJump)
            {
                myRigidbody.linearVelocityX = -movementSpeedMax;
            }
        }

        if (moveAction.ReadValue<Vector2>().x > 0)
            {
            if (myRigidbody.linearVelocityX < movementSpeedMax)
            {
                myRigidbody.linearVelocityX += movementSpeed * Time.deltaTime;
            }
            // VILMER :3
            //else
            else if (myRigidbody.linearVelocityX > movementSpeedMax && !leaveLeftWall && !doingChargeJump)
            {
                myRigidbody.linearVelocityX = movementSpeedMax;
            }
        }
        // VILMER :D
        if (myRigidbody.linearVelocityX < 0)
        {
            //chargeJump.eyes.transform.position = new Vector2(transform.position.x - 0.4f, transform.position.y);
        }
        else if (myRigidbody.linearVelocityX > 0)
        {
            //chargeJump.eyes.transform.position = new Vector2(transform.position.x + 0.4f, transform.position.y);
        }
        else
        {
            //chargeJump.eyes.transform.position = transform.position;
        }
        if ((grounded && moveAction.ReadValue<Vector2>().x == 0) || (moveAction.ReadValue<Vector2>().x < 0 && myRigidbody.linearVelocityX > 0 && onGround) || (moveAction.ReadValue<Vector2>().x > 0 && myRigidbody.linearVelocityX < 0 && onGround))
        {
            if (myRigidbody.linearVelocityX > 0 + movementDeceleration * Time.deltaTime)
            {
                myRigidbody.linearVelocityX -= movementDeceleration * Time.deltaTime;
            }
            else if (myRigidbody.linearVelocityX < 0 - movementDeceleration * Time.deltaTime)
            {
                myRigidbody.linearVelocityX += movementDeceleration * Time.deltaTime;
            }
            else
            {
                myRigidbody.linearVelocityX = 0;
            }
            if (moveAction.ReadValue<Vector2>().x == 0 && myRigidbody.linearVelocityY > 0 && !doingChargeJump && !jumping)
            {
                myRigidbody.linearVelocityY = 0;
            }
        }
    }
    private void JumpHandling() 
    {
        if (pressingJump && onGround && !jumping && !chargeJumpIsPressed && !pressWallJump)
        {
            myRigidbody.linearVelocityY = jumpForce;
            jumpTime = 0;
            jumping = true;
            onGround = false;
            stopJump = false;
            grounded = false;
            audioSource.PlayOneShot(jumpSounds[jumpSound]);
            CycleJumpSound();
        }
    }
    private void JumpHandlingP2()
    {
        if (jumping)
        {
            jumpTime += Time.deltaTime;
        }
        if (!jumpAction.IsPressed() && !stopJump)
        {
            stopJump = true;
            if (jumpTime < jumpTimeMin)
            {
                jumpTime = jumpTimeMin;
            }
            if (jumpForce - jumpTime * gravityScale * (9.81f / jumpReduceMulti) >= 0)
            {
                myRigidbody.linearVelocityY -= jumpForce - jumpTime * gravityScale * (9.81f / jumpReduceMulti);
            }
        }
        if (!pressingJump)
        {
            jumping = false;
        }
    }

    private void WallJump()
    {
        if ((pressingJump && !onGround && !pressWallJump && !jumping) || (pressWallJump && canWallJump))
        {
            if (onLeftWall)
            {
                myRigidbody.linearVelocityY = wallJumpForceY;
                myRigidbody.linearVelocityX = wallJumpForceX;
                leaveLeftWall = true;
                pressWallJump = true;
                onLeftWall = false;
                canWallJump = false;
                audioSource.PlayOneShot(jumpSounds[jumpSound]);
                CycleJumpSound();
            }
            if (onRightWall)
            {
                myRigidbody.linearVelocityY = wallJumpForceY;
                myRigidbody.linearVelocityX = -wallJumpForceX;
                leaveRightWall = true;
                pressWallJump = true;
                onRightWall = false;
                canWallJump = false;
                audioSource.PlayOneShot(jumpSounds[jumpSound]);
                CycleJumpSound();
            }
        }
        if(!pressingJump)
        {
            pressWallJump = false;
        }
    }

    void Look()
    {
        CameraPoint = transform.position;
        if (lookUpTimer >= lookSwitch)
        {
            CameraPoint.y += lookAlteration;
        }
        if (lookDownTimer >= lookSwitch)
        {
            CameraPoint.y -= lookAlteration;
        }
    }

    private void CycleJumpSound()
    {
        jumpSound++;
        if (jumpSound == jumpSounds.Length)
        {
            jumpSound = 0;
        }
    }
}