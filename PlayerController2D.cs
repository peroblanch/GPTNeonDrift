using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float airAcceleration = 3f;
    public float groundAcceleration = 40f;
    public float maxSpeed = 8f;

    [Header("Jump")]
    public float jumpForce = 11f;
    public int maxAirJumps = 1;

    [Header("Dash (optional)")]
    public float dashSpeed = 18f;
    public float dashTime = 0.18f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool jumpPressed;
    private bool dashPressed;
    private bool isGrounded;
    private int airJumpsLeft;
    private float dashTimer = 0f;
    private bool isDashing = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        airJumpsLeft = maxAirJumps;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump"))
            jumpPressed = true;
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            dashPressed = true;
    }

    void FixedUpdate()
    {
        CheckGround();

        if (isDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0) isDashing = false;
            // maintain dash velocity
            return;
        }

        float targetSpeed = horizontalInput * moveSpeed;
        float accel = isGrounded ? groundAcceleration : airAcceleration;
        float newVelX = Mathf.MoveTowards(rb.velocity.x, targetSpeed, accel * Time.fixedDeltaTime);
        newVelX = Mathf.Clamp(newVelX, -maxSpeed, maxSpeed);

        Vector2 vel = rb.velocity;
        vel.x = newVelX;
        rb.velocity = vel;

        if (jumpPressed)
        {
            if (isGrounded)
            {
                Jump();
            }
            else if (airJumpsLeft > 0)
            {
                airJumpsLeft--;
                Jump();
            }
            jumpPressed = false;
        }

        if (dashPressed && !isDashing)
        {
            StartDash();
            dashPressed = false;
        }
    }

    private GameScoreManager scoreManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        airJumpsLeft = maxAirJumps;
        scoreManager = FindObjectOfType<GameScoreManager>();
    }

    private void Jump()
    {
        Vector2 v = rb.velocity;
        v.y = 0f;
        rb.velocity = v;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (scoreManager != null)
            scoreManager.OnPlayerAction(); // reward timing if near beat
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashTime;
        Vector2 dir = Vector2.right * Mathf.Sign(transform.localScale.x);
        if (horizontalInput < -0.1f) dir = Vector2.left;
        rb.velocity = dir.normalized * dashSpeed;
    }

    private void CheckGround()
    {
        if (groundCheck == null)
            isGrounded = Physics2D.OverlapCircle((Vector2)transform.position + Vector2.down * 0.6f, groundCheckRadius, groundLayer);
        else
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded) airJumpsLeft = maxAirJumps;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (groundCheck != null) Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        else Gizmos.DrawWireSphere((Vector2)transform.position + Vector2.down * 0.6f, groundCheckRadius);
    }

    
}
