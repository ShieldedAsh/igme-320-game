using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAugments))]
public class PlayerMovement : MonoBehaviour
{
    //component refs
    private Rigidbody2D rb;
    private Collider2D col;

    //movement actions
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction jetpackAction;

    //movement refs
    private float moveX;
    private float facingDirection = 1f;
    [SerializeField] private float speed = 5f;

    //jump refs
    private bool jumpPressed;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private LayerMask groundLayer;

    //jetpack refs
    [SerializeField] private float jetpackFuel = 1f;
    public float jpackFuel => jetpackFuel;
    [SerializeField] private float jetpackInitialBoost = 2.5f;
    private bool jetpackInUse;
    [SerializeField] private float jetpackCooldown = 3f;
    [SerializeField] private float jetpackForce = 10f;

    //augments
    private PlayerAugments augments;

    //animator
    [SerializeField] protected Animator animator;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        jetpackAction = InputSystem.actions.FindAction("Jetpack");

        augments = GetComponent<PlayerAugments>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        moveX = moveAction.ReadValue<Vector2>().x;

       
        if (moveX < 0 && facingDirection > 0)
        {
            facingDirection = -1f;
            FlipSprite();
        }
       
        else if (moveX > 0 && facingDirection < 0)
        {
            facingDirection = 1f;
            FlipSprite();
        }

        if (jumpAction.WasPressedThisFrame())
        {
            jumpPressed = true;
        }

        if (jetpackAction.IsInProgress())
        {
            jetpackInUse = true;
        }
    }

    void FixedUpdate()
    {

        float currentSpeed = augments.stats.MoveSpeed.Apply(speed);
        //movement in x dir
        rb.linearVelocity = new Vector2(moveX * currentSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            //check if player is grounded
            bool grounded = IsGrounded();

            if (grounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
            }

            jumpPressed = false;
        }

        //if jetpack is being held
        if (jetpackInUse)
        {
            //and there is fuel
            if (jetpackFuel >= 0.0f)
            {
                if (jetpackFuel == 1.0f)
                {
                    rb.AddForceY(jetpackInitialBoost, ForceMode2D.Impulse);
                }

                rb.gravityScale = 0.2f;
                jetpackFuel -= Time.fixedDeltaTime;
            }
        }

        if (jetpackFuel <= 0.0f)
        {
            jetpackInUse = false;
            rb.gravityScale = 1;
        }

        if (IsGrounded() && jetpackFuel <= 0.0f)
        {
            jetpackCooldown -= Time.fixedDeltaTime;

            if (jetpackCooldown <= 0.0f)
            {
                jetpackFuel = 1f;
                jetpackCooldown = 3f;
            }
        }
        UpdateAnimator();
    }

    public void RestoreJetpackFuel(float fuel)
    {
        jetpackFuel = Mathf.Clamp01(fuel);
        jetpackInUse = false;

        if (rb != null)
        {
            rb.gravityScale = 1.0f;
        }
    }

    private bool IsGrounded()
    {
        //get bounds of collider
        Bounds colBounds = col.bounds;
        //send a raycast down
        RaycastHit2D hit = Physics2D.BoxCast(colBounds.center, colBounds.size, 0f, Vector2.down, 0.05f, groundLayer);
        //if hit collider isnt null, you hit something, which means you're grounded
        return hit.collider != null;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        bool grounded = IsGrounded();

        // Walk only when moving horizontally on the ground
        bool walking = Mathf.Abs(moveX) > 0.01f && grounded;

        animator.SetBool("IsWalking", walking);
        animator.SetBool("IsGrounded", grounded);

       
    }

    void FlipSprite()
    {
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }
}
