using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;


    
    //Scriptable object which holds all the player's movement parameters.
    public PlayerTypeData data; //NOT USED AT THE MOMENT
    private InputSystem_Actions _actions;
    
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    public Animator animator;
    private BoxCollider2D playerCollider;
    //particle System
    [SerializeField] ParticleSystem smokeFX;
    [SerializeField] ParticleSystem runFX;
    
    [Header("Player Settings")]
    [SerializeField] string playerName = "Roro";
    
    [Header("Movement Setting")]
    [SerializeField] float moveSpeed = 5f;
    private float _horizontal;
    private float speedMultiplier = 1f;
    
    [Header("Dash Settings")]
    [SerializeField] float dashSpeed = 20f;
    [SerializeField] float dashDuration = 0.1f;
    [SerializeField] float dashCooldown = 0.1f;
    private bool isDashing; //false
    private bool canDash = true;
    //effetto per il dash
    TrailRenderer trailRenderer;
    
    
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
    
    [Header("Platform Check")]
    public bool isOnPlatform;
    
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
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _actions = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>(); 
    }

    void OnEnable()
    {
        // Iscrizione agli eventi del gestore input globale
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnMovePerformed += HandleMoveInput;
            InputManager.Instance.OnMoveCanceled += HandleMoveCanceledInput;
            InputManager.Instance.OnJumpPerformed += HandleJumpPerformedInput;
            InputManager.Instance.OnJumpCanceled += HandleJumpCanceledInput;
            InputManager.Instance.OnDashPerformed += HandleDashInput;
            InputManager.Instance.OnDropPlatPerformed += HandleDropPlatInput;
        }
    }

    void OnDisable()
    {
        // Disiscrizione per prevenire memory leak
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnMovePerformed -= HandleMoveInput;
            InputManager.Instance.OnMoveCanceled -= HandleMoveCanceledInput;
            InputManager.Instance.OnJumpPerformed -= HandleJumpPerformedInput;
            InputManager.Instance.OnJumpCanceled -= HandleJumpCanceledInput;
            InputManager.Instance.OnDashPerformed -= HandleDashInput;
            InputManager.Instance.OnDropPlatPerformed -= HandleDropPlatInput;
        }
    }
    
    private void Start()
    {
        isFacingRight = true;
        trailRenderer = GetComponent<TrailRenderer>();
        playerCollider = GetComponent<BoxCollider2D>();
        SpeedBoostItem.onSpeedBoost += ProcessSpeedBoost;
    }

    private void Update()
    {
        //passiamo i parametri all'animator in modo da far funzionare le transizioni
        if (animator != null)
        {
            animator.SetFloat("yVelocity", rb.linearVelocityY);
            animator.SetFloat("magnitude", rb.linearVelocity.magnitude);
            animator.SetBool("isWallSliding", isWallSliding);
        }
    }
    private void FixedUpdate()
    {
        if (isDashing) return;
        
        GroundCheck();
        ProcessGravity();
        ProcessWallSlide();
        ProcessWallJump();
        
            if (!isWallJumping)
            {
                rb.linearVelocity = new Vector2(_horizontal * moveSpeed * speedMultiplier,rb.linearVelocity.y);
                Turn();
            }
        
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
    
    #region PLAYER_CONTROLS / CALLBACKS DA INPUT MANAGER
    //Move
    private void HandleMoveInput(Vector2 direction)
    {
        _horizontal = direction.x;
    }

    private void HandleMoveCanceledInput()
    {
        _horizontal = 0f;
    }
    
    private void HandleDashInput()
    {
        if (canDash)
        {
            StartCoroutine(DashCoroutine());
        }
    }
    
    private void HandleDropPlatInput()
    {
        if (isGrounded && isOnPlatform && playerCollider.enabled)
        {
            StartCoroutine(DisablePlayerCollider(0.25f));
        }
    }
    
    //JUMP METHODS
    private void HandleJumpPerformedInput()
    {
        if (jumpsRemaining > 0)
        {
            //Tenere premuto il pulsante salto permettera di saltare alla massima forza
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            if (animator != null)
            {
                animator.SetTrigger("jump");
            }
            smokeFX.Play();
        }
        
        //wall jump
        if (wallJumpTimer > 0)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y); //jump away from wall
            wallJumpTimer = 0;
            if (animator != null)
            {
                animator.SetTrigger("jump");
            }
            smokeFX.Play();

            //Force Turn
            if (transform.localScale.x != wallJumpDirection) //if we are not facing the direction we are jumping
            {
                isFacingRight = !isFacingRight;
                Vector3 ls = transform.localScale;
                ls.x *= -1f;
                transform.localScale = ls;
                if (animator != null)
                {
                    animator.SetTrigger("jump");
                }
                smokeFX.Play();
            }
            
            Invoke(nameof(CancelWallJump), wallJumpTime + 0.1f); //Wall Jump = 0.5f -- JumpAgain = 0.6f
        }
    }

    private void HandleJumpCanceledInput()
    {
        if (jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            jumpsRemaining--;
            if (animator != null)
            {
                animator.SetTrigger("jump");
            }
            smokeFX.Play();
        }
    }
    
    #endregion
    #region FISICA E COROUTINES

    private void Turn()
    {
        if (isFacingRight && _horizontal < 0 || !isFacingRight && _horizontal > 0)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
            runFX.transform.localScale = ls; //flip particle
            
            if (rb.linearVelocityY == 0)
            {
                smokeFX.Play();
            }
        }
    }
    //Metodo per l'aumento momentaneo della velocità del giocatore
    void ProcessSpeedBoost(float multiplier)
    {
        StartCoroutine(SpeedBoostCoroutine(multiplier));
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
            wallJumpDirection = transform.localScale.x; //walljump direction, negative value for player walljump in opposite direction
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
    
    private IEnumerator SpeedBoostCoroutine(float multiplier)
    {
        speedMultiplier = multiplier;
        runFX.Play(); //particles
        yield return new WaitForSeconds(2f);
        speedMultiplier = 1f;
        runFX.Stop(); //particles
    }
    
    private IEnumerator DashCoroutine()
    {
        Physics.IgnoreLayerCollision(7,8, true); //iframe on Dash
        canDash = false;
        isDashing = true;
        trailRenderer.emitting = true;
        
        //float dashDirection = isFacingRight ? -1 : 1;
        
        rb.linearVelocity = new Vector2(_horizontal * dashSpeed, rb.linearVelocity.y); //Dash Movement
        
        yield return new WaitForSeconds(dashDuration);
        
        //return to normal speed, bool, trailRenderer
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        isDashing = false;
        trailRenderer.emitting = false;
        Physics.IgnoreLayerCollision(7,8, false);
        
        //wait dashCoolDown for next Dash
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
    

    #endregion
    #region COLLIDERS

    private IEnumerator DisablePlayerCollider(float disableTime)
    {
        playerCollider.enabled = false;
        yield return new WaitForSeconds(disableTime);
        playerCollider.enabled = true;
    }
    //Eventi collisione
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = false;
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
