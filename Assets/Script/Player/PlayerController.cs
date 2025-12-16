using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Scriptable object which holds all the player's movement parameters.
    public PlayerTypeData data;
    private InputSystem_Actions _actions;
    
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    public Animator animator;
    public ParticleSystem smokeFX;
    [Header("Player Settings")]
    //[SerializeField] string playerName = "Bob";
    
    [Header("Movement Setting")]
    [SerializeField] float walkSpeed = 5f;
    private float _horizontal;
    
    [Header("Jump Settings")]
    [SerializeField] float jumpForce = 10f;
    public int maxJumps = 2;
    private int jumpsRemaining;
    
    [Header("Wall Movement")]
    [SerializeField] float wallSlideSpeed = 2f;
    //Parametri WallJump
    private float wallJumpDirection;
    private float wallJumpTime = 0.5f;
    private float wallJumpTimer;
    public Vector2 wallJumpPower = new Vector2(5f, 10f);
    
    
    [Header("Gravity")]
    [SerializeField] float baseGravity = 2f;
    [SerializeField] float maxFallSpeed = 18f;
    [SerializeField] float fallSpeedMutiplier = 2f;
    
    [Header("Ground Check")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheckTransform;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.57f, 0.04f);
    
    [Header("Wall Check")]
    [SerializeField] LayerMask wallLayer;
    [SerializeField] Transform wallCheckTransform;
    [SerializeField] private Vector2 wallCheckSize = new Vector2(0.04f, 1f);
    
    

    
    
    #region STATE PARAMETERS
    //Variables control the various actions the player can perform at any time.
    //These are fields which can are public allowing for other scripts to read them
    //but can only be privately written to.
    public bool isFacingRight { get; private set; }
    private bool isWallSliding;
    private bool isGrounded;
    private bool isWallJumping;
    #endregion
    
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
        GroundCheck();
        ProcessGravity();
        ProcessWallSlide();
        ProcessWallJump();
        if (!isWallJumping)
        {
            rb.linearVelocity = new Vector2(_horizontal * walkSpeed,rb.linearVelocity.y);
            Turn();
        }
        
        //passiamo i parametri all'animator in modo da far funzionare le transizioni
        animator.SetFloat("yVelocity", rb.linearVelocityY);
        animator.SetFloat("magnitude", rb.linearVelocity.magnitude);
        animator.SetBool("isWallSliding", isWallSliding);
    }

    private void FixedUpdate()
    {
        
        
        //Convert this to a vector and apply to rigidbody
        /*
         * what AddForce() will do
         * RB.velocity = new Vector2(RB.velocity.x + (Time.fixedDeltaTime  * speedDif * accelRate) / RB.mass, RB.velocity.y);
         * Time.fixedDeltaTime is by default in Unity 0.02 seconds equal to 50 FixedUpdate() calls per second
         */
        
        
        
    }
    
    private void ProcessGravity()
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

    private void ProcessWallSlide()
    {
        //Not on ground & On A wall e quando il movimento è !=0
        if (!isGrounded & WallCheck() & _horizontal !=0)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocityX, Mathf.Max(rb.linearVelocityY, -wallSlideSpeed)); //caps fall rate 
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void ProcessWallJump()
    {
        if (isWallSliding)
        {
            isWallJumping = false;
            wallJumpDirection = -transform.localScale.x;
            wallJumpTimer = wallJumpTime;
            
            CancelInvoke(nameof(CancelWallJump));
        }
        else if (wallJumpTimer > 0)
        {
            wallJumpTimer -= Time.deltaTime;
        }
    }

    private void CancelWallJump()
    {
        isWallJumping = false;
    }
    
    #region PLAYER_CONTROLS
    private void Movement(InputAction.CallbackContext context)
    {
        _horizontal = context.ReadValue<Vector2>().x;
  
        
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
        if (jumpsRemaining > 0)
        {
            if (context.performed)
            {
                //Tenere premuto il pulsante salto permettera di saltare alla massima forza
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpsRemaining--;
                animator.SetTrigger("jump");
                smokeFX.Play();
            }
            else if (context.canceled)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                jumpsRemaining--;
                animator.SetTrigger("jump");
                smokeFX.Play();
            }
        }
        
        //wall jump
        if (context.performed && wallJumpTimer > 0)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y); //jump away from wall
            wallJumpTimer = 0;
            animator.SetTrigger("jump");
            smokeFX.Play();

            //Force Turn
            if (transform.localScale.x != wallJumpDirection) //if we are not facing the direction we are jumping
            {
                isFacingRight = !isFacingRight;
                Vector3 ls = transform.localScale;
                ls.x *= -1f;
                transform.localScale = ls;
                animator.SetTrigger("jump");
                smokeFX.Play();
            }
            
            Invoke(nameof(CancelWallJump), wallJumpTime + 0.1f); //Wall Jump = 0.5f -- JumpAgain = 0.6f
        }
    }

    private void Turn()
    {
        if (isFacingRight && _horizontal < 0 || !isFacingRight && _horizontal > 0)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
            
            if (rb.linearVelocityY == 0)
            {
                smokeFX.Play();
            }
        }
    }
    #endregion
    
    #region CHECK METHODS

    private void GroundCheck()
    {
        if(Physics2D.OverlapBox(groundCheckTransform.position, groundCheckSize, 0, groundLayer))
        {
            jumpsRemaining = maxJumps;
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    private bool WallCheck()
    {
        return Physics2D.OverlapBox(wallCheckTransform.position, wallCheckSize, 0, wallLayer);
    }
    
    //debug only in viewport
    private void OnDrawGizmosSelected()
    {
        if (groundCheckTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(groundCheckTransform.position, groundCheckSize);
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(wallCheckTransform.position, wallCheckSize);
        }
    }
    
    #endregion
}
