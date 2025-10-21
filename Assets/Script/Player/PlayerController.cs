using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Scriptable object which holds all the player's movement parameters.
    public PlayerTypeData Data;
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    
    
    [Header("Player Settings")]
    //[SerializeField] string playerName = "Bob";
    [SerializeField] float walkSpeed = 1f;
    [SerializeField] float jumpForce = 1f;
    
    private Vector2 _movementDirection;

    #region STATE PARAMETERS
    //Variables control the various actions the player can perform at any time.
    //These are fields which can are public allowing for other sctipts to read them
    //but can only be privately written to.
    public bool isFacingRight { get; private set; }
    public float lastOnGroundTime { get; private set; }
    private bool _isGrounded;
    #endregion
    
    [Header("Grounding")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheckTransform;
    [SerializeField] private float groundCheckRadius;


    private InputSystem_Actions Actions;
    private float _horizontal;

    void Awake()
    {
        Actions = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>(); 
    }

    void OnEnable()
    {
        //attivare InputSystem Player
        Actions.Player.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        Actions.Player.Move.performed += Movement;
        Actions.Player.Jump.performed += Jump;
        
        //check di quando l'azione smette di essere eseguita
        Actions.Player.Move.canceled += Movement;
        Actions.Player.Jump.canceled += Jump;
        
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        Actions.Player.Disable();
        
        //Quando l' [Nome] viene performata un metodo viene dissociato
        Actions.Player.Move.performed -= Movement;
        Actions.Player.Jump.performed -= Jump;
    }
    
    private void Start()
    {
        isFacingRight = true;
    }

    private void Update()
    {
        #region TIMERS
        lastOnGroundTime -= Time.deltaTime;
        #endregion
        
        
        //check direzione sprite
        if (_movementDirection.x != 0)
        {
            CheckDirectionToFace(_movementDirection.x > 0);
        }

        
        
        
        #region COLLISION CHECKS
        //Ground Check
        /*Checks if a Collider falls within a circular area.
         The circle is defined by its centre coordinate in world space and by its radius. 
         The circle is defined by its centre coordinate in world space and by its radius. 
         The optional layerMask allows the test to check only for objects on specific layers.*/
        if(Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer))
        {
            lastOnGroundTime = 0.1f;
            _isGrounded = true;
        }
        else
        {
            lastOnGroundTime -= Time.deltaTime;
            _isGrounded = false;
        }
        #endregion
        //rb.linearVelocityX = horizontal *  walkSpeed;
    }

    private void FixedUpdate()
    {
        //rb.linearVelocity = new Vector2(horizontal * walkSpeed, rb.linearVelocity.y);
        
        //Convert this to a vector and apply to rigidbody
        /*
         * what AddForce() will do
         * RB.velocity = new Vector2(RB.velocity.x + (Time.fixedDeltaTime  * speedDif * accelRate) / RB.mass, RB.velocity.y);
         * Time.fixedDeltaTime is by default in Unity 0.02 seconds equal to 50 FixedUpdate() calls per second
         */
        rb.AddForce(_horizontal * Vector2.right, ForceMode2D.Force);
    }

    //debug only in viewport
    private void OnDrawGizmosSelected()
    {
        if (groundCheckTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
        }
    }

    #region PLAYER_CONTROLS
    private void Movement(InputAction.CallbackContext context)
    {
        #region INPUT HANDLER
        _horizontal = Actions.Player.Move.ReadValue<Vector2>().x;
        #endregion
        
        //Calculate the direction we want to move in and our desired velocity
        float targetSpeed = _horizontal * Data.runMaxSpeed;
        
        #region Calculate AccelRate
        float accelRate;
        //Gets an acceleration value based on if we are accelerating (includes turning) 
        //or trying to decelerate (stop). As well as applying a multiplier if we're airborne.
        if (lastOnGroundTime > 0)
        {
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? Data.runAccelAmount : Data.runDeccelAmount;

        }
        else
        {
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? Data.runAccelAmount * Data.accelInAir : Data.runDeccelAmount * Data.deccelInAir;
        }
        #endregion
        
        #region Conserve Momentum
        //We won't slow the player down if they are moving in their desired direction but at a greater speed than their maxSpeed
        if(Data.doConserveMomentum && Mathf.Abs(rb.linearVelocity.x) > Mathf.Abs(targetSpeed) && Mathf.Sign(rb.linearVelocity.x) == Mathf.Sign(targetSpeed) && Mathf.Abs(targetSpeed) > 0.01f && lastOnGroundTime < 0)
        {
            //Prevent any deceleration from happening, or in other words conserve are current momentum
            //You could experiment with allowing for the player to slightly increae their speed whilst in this "state"
            accelRate = 0; 
        }
        #endregion
        
        //Calculate difference between current velocity and desired velocity
        float speedDif = targetSpeed - rb.linearVelocity.x;
        
        //Calculate force along x-axis to apply to thr player
        _horizontal = speedDif * accelRate;
        
        
    }
    

    private void Jump(InputAction.CallbackContext context)
    {
        //Not used since no jump implemented here, but may be useful if you plan to implement your own
        /*
        #region Add Bonus Jump Apex Acceleration
        //Increase are acceleration and maxSpeed when at the apex of their jump, makes the jump feel a bit more bouncy, responsive and natural
        if ((IsJumping || IsWallJumping || _isJumpFalling) && Mathf.Abs(RB.velocity.y) < Data.jumpHangTimeThreshold)
        {
            accelRate *= Data.jumpHangAccelerationMult;
            targetSpeed *= Data.jumpHangMaxSpeedMult;
        }
        #endregion
        */
        if (context.performed &&  _isGrounded)
        {
                rb.linearVelocityY = jumpForce;
        }
    }

    private void Turn()
    {
        //stores scale and flips the player along the x axis, 
        Vector3 scale = transform.localScale; 
        scale.x *= -1;
        transform.localScale = scale;

        isFacingRight = !isFacingRight;
    }
    #endregion
    
    #region CHECK METHODS

    private void CheckDirectionToFace(bool isMovingRight)
    {
        if (isMovingRight != isFacingRight)
        {
            Turn();
        }
    }
    #endregion
   
}
