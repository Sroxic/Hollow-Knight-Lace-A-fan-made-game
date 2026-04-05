using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerState currentState;
    public PlayerIdleState idleState;
    public PlayerJumpState jumpState;
    public PlayerMoveState moveState;
    public PlayerDashState dashState;

    [Header("Components")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;

    [Header("Movement variable")]
    [SerializeField] private float speed;
    [SerializeField] private float dashSpeed;
    [SerializeField] private float sprintSpeed;

    [SerializeField] private float dashDuration;
    [SerializeField] private float dashCooldown;

    [SerializeField] private float jumpForce;
    [SerializeField] private float nomalGravity;
    [SerializeField] private float jumpGravity;
    [SerializeField] private float fallGravity;
    [SerializeField] private float jumpCut;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jbufferTime;
    private Vector2 moveInput;

    public float FaceDirection {get; set;}
    public Vector2 MoveInput => moveInput;
    public float Speed => speed;
    public float DashSpeed=> dashSpeed;
    public float SprintSpeed=> sprintSpeed;
    public float DashDuration => dashDuration;
    public float JumpForce => jumpForce;
    public float NomalGravity => nomalGravity;
    public float JumpGravity => jumpGravity;
    public float FallGravity => fallGravity;
    public float JumpCut => jumpCut;

    public float DashCooldown => dashCooldown;
    public float DCooldownCounter { get; set; }
    public float CoyoteCounter { get; set; }
    public float JBufferCounter { get; set; }
    public bool JumpCheck {  get; set; }
    public bool SprintCheck {  get; set; }

    public bool JumpHolding { get; private set; }
    public bool DashHolding { get; private set; }

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkW;
    [SerializeField] private float checkH;

    [SerializeField] private LayerMask groundLayer;

    private Vector2 boxSize;
    public bool IsGrounded { get; set; }


    private void Awake()
    {
        idleState = new PlayerIdleState(this);
        jumpState = new PlayerJumpState(this);
        moveState = new PlayerMoveState(this);
        dashState = new PlayerDashState(this);
    }

    private void Start()
    {
        FaceDirection = 1;
        rb.gravityScale = nomalGravity;
        currentState = idleState; 
    }

    private void Update()
    {
        boxSize = new Vector2(checkW, checkH);
        CheckGrounded();
       
        HandleAnim();

        HandleCounter();
 
        currentState.Update();
    }


    private void FixedUpdate()
    {
        ApplyGravity();
        currentState.FixedUpdate();
    }

    public void ApplyGravity()
    {
        if (rb.velocity.y <= 0f && !IsGrounded)
            rb.gravityScale = fallGravity;
        else if (Mathf.Abs(rb.velocity.y ) < 0.01f && IsGrounded)
            rb.gravityScale = nomalGravity;
    }

    public void ChangeState(PlayerState newState)
    {
        if (currentState == newState) return;
            currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void CheckGrounded()
    {
        IsGrounded = Physics2D.OverlapBox(groundCheck.position, boxSize, 0f, groundLayer);
    }

    public void HandleCounter()
    {
        //Jump Counter
        if (IsGrounded)
        {
            CoyoteCounter = coyoteTime;
        }
        else
        {

            CoyoteCounter -= Time.deltaTime;
        }
        if (JBufferCounter > 0f)
        {
            JBufferCounter -= Time.deltaTime;
        }
        //Dash Counter
        if(DCooldownCounter > 0f)
            DCooldownCounter -= Time.deltaTime;

    }
  

    public void HandleAnim()
    { 
        anim.SetBool("isGrounded", IsGrounded);
        anim.SetFloat("yVelocity", rb.velocity.y);
    }

    public void Flip() 
    {
       
        if (moveInput.x > 0.1)
            FaceDirection = 1;
        else if (moveInput.x < -0.1)
            FaceDirection = -1;
        transform.localScale = new Vector3(FaceDirection,1,1);
    }

    public float moveDir()
    {
        if(DashHolding && SprintCheck)
        {
            if (Mathf.Abs(moveInput.x) > 0.01f)
                return moveInput.x;
            return FaceDirection;
        }
        return moveInput.x;
    }
    private void OnMove(InputValue value)
    {
      
        Vector2 move = value.Get<Vector2>();
        moveInput = move;
    }
    private void OnJump(InputValue value)
    {
        JumpHolding = value.isPressed;
        if (JumpHolding)
        {
            JBufferCounter = jbufferTime;
            JumpCheck = true;
        }
    }
    private void OnDash(InputValue value)
    {
        DashHolding = value.isPressed;
        if (DashHolding && DCooldownCounter <= 0) 
        {
            ChangeState(dashState);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position,new Vector2(checkW, checkH));
    }
}
