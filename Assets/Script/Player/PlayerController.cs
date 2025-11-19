using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Scriptable object which holds all the player's movement parameters.
    public PlayerTypeData data;
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    
    
    [Header("Player Settings")]
    //[SerializeField] string playerName = "Bob";
    
    [Header("Movement Setting")]
    [SerializeField] float walkSpeed = 5f;
    private Vector2 _movementDirection;
    private float _horizontal;
    
    [Header("Jump Settings")]
    [SerializeField] float jumpForce = 10f;
    public int maxJumps = 2;
    private int jumpsRemaining;
    
    [Header("Grounding")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheckTransform;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    
    [Header("Gravity")]
    [SerializeField] float baseGravity = 2f;
    [SerializeField] float maxFallSpeed = 18f;
    [SerializeField] float fallSpeedMutiplier = 2f;


    #region STATE PARAMETERS
    //Variables control the various actions the player can perform at any time.
    //These are fields which can are public allowing for other scripts to read them
    //but can only be privately written to.
    public bool isFacingRight { get; private set; }
    #endregion
    
    private InputSystem_Actions _actions;
  

    void Awake()
    {
        _actions = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>(); 
    }

    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.Player.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        _actions.Player.Move.performed += Movement;
        _actions.Player.Jump.performed += Jump;
        
        //check di quando l'azione smette di essere eseguita
        _actions.Player.Move.canceled += Movement;
        _actions.Player.Jump.canceled += Jump;
        
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.Player.Disable();
        
        //Quando l' [Nome] viene performata un metodo viene dissociato
        _actions.Player.Move.performed -= Movement;
        _actions.Player.Jump.performed -= Jump;
    }
    
    private void Start()
    {
        isFacingRight = true;
    }

    private void Update()
    {
        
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
        
        #endregion
    }

    private void FixedUpdate()
    {
        
        
        //Convert this to a vector and apply to rigidbody
        /*
         * what AddForce() will do
         * RB.velocity = new Vector2(RB.velocity.x + (Time.fixedDeltaTime  * speedDif * accelRate) / RB.mass, RB.velocity.y);
         * Time.fixedDeltaTime is by default in Unity 0.02 seconds equal to 50 FixedUpdate() calls per second
         */
        rb.linearVelocity = new Vector2(_horizontal * walkSpeed,rb.linearVelocity.y);
        GroundCheck();
        Gravity();
    }
    
    private void Gravity()
    {
        if (rb.linearVelocity.y < 0) //stiamo cadendo?
        {
            rb.gravityScale = baseGravity * fallSpeedMutiplier; //si cade più velocemente
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocityY, -maxFallSpeed));
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }
    
    #region PLAYER_CONTROLS
    private void Movement(InputAction.CallbackContext context)
    {
        #region INPUT HANDLER

        _horizontal = context.ReadValue<Vector2>().x;
        #endregion
        /*
         Old code?
        //Calculate the direction we want to move in and our desired velocity
        float targetSpeed = _horizontal * data.runMaxSpeed;
        
        #region Calculate AccelRate
        float accelRate;
        //Gets an acceleration value based on if we are accelerating (includes turning) 
        //or trying to decelerate (stop). As well as applying a multiplier if we're airborne.
        if (lastOnGroundTime > 0)
        {
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? data.runAccelAmount : data.runDeccelAmount;

        }
        else
        {
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? data.runAccelAmount * data.accelInAir : data.runDeccelAmount * data.deccelInAir;
        }
        #endregion
        
        #region Conserve Momentum
        //We won't slow the player down if they are moving in their desired direction but at a greater speed than their maxSpeed
        if(data.doConserveMomentum && Mathf.Abs(rb.linearVelocity.x) > Mathf.Abs(targetSpeed) && Mathf.Sign(rb.linearVelocity.x) == Mathf.Sign(targetSpeed) && Mathf.Abs(targetSpeed) > 0.01f && lastOnGroundTime < 0)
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
        */
        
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
        if (jumpsRemaining > 0)
        {
            if (context.performed)
            {
                //Tenere premuto il pulsante salto permettera di saltare alla massima forza
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpsRemaining--;
            }
            else if (context.canceled)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                jumpsRemaining--;
            }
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

    private void GroundCheck()
    {
        if(Physics2D.OverlapBox(groundCheckTransform.position, groundCheckSize, 0, groundLayer))
        {
            jumpsRemaining = maxJumps;
        }
    }
    
    private void CheckDirectionToFace(bool isMovingRight)
    {
        if (isMovingRight != isFacingRight)
        {
            Turn();
        }
    }
    
    //debug only in viewport
    private void OnDrawGizmosSelected()
    {
        if (groundCheckTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(groundCheckTransform.position, groundCheckSize);
        }
    }
    #endregion
   
}
