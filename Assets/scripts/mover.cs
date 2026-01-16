using UnityEngine;

public class mover : MonoBehaviour
{
    private Rigidbody rb;
    private bool isGrounded = true;
    private bool isMoving = true;

    [SerializeField] float moveSpeed = 7f;
    [Header("Jump Settings")]
    [SerializeField] float jumpVelocity = 12f;      // vertical velocity applied on jump
    [SerializeField] float fallMultiplier = 3f;
    [SerializeField] float lowJumpMultiplier = 2f;
    [SerializeField] float coyoteTime = 0.12f;      // seconds after leaving ground where jump is still allowed
    [SerializeField] float jumpBufferTime = 0.08f;  // seconds before landing where jump input is buffered

    // runtime timers
    float coyoteTimer = 0f;
    float jumpBufferTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // prevents tipping
        Physics.gravity = new Vector3(0, -20f, 0); // strong, fast gravity
    }

    void Update()
    {
        // Stop all movement & jumping if not moving
        if (!isMoving) return;

        // Movement (physics-based)
        float xValue = Input.GetAxis("Horizontal");
        float zValue = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(xValue, 0, zValue) *1.5f* moveSpeed;
        Vector3 newPos = rb.position + move * Time.deltaTime;
        rb.MovePosition(newPos);

        // Jump input buffering
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferTimer = jumpBufferTime;
        }

        // update timers
        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;

        // Try to perform jump if buffered and within coyote time
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            PerformJump();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        // Apply gravity multipliers for snappier feel
        Vector3 vel = rb.linearVelocity;
        if (vel.y < 0)
        {
            vel += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (vel.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            vel += Vector3.up * Physics.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
        rb.linearVelocity = vel;
    }

    void PerformJump()
    {
        // reset vertical velocity then set to jumpVelocity for consistent results
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        v.y = jumpVelocity;
        rb.linearVelocity = v;
        isGrounded = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            isMoving = false;  // Stops player completely
            rb.linearVelocity = Vector3.zero; // stop any leftover momentum
            Debug.Log("Stopped after hitting: " + collision.gameObject.name);
        }
        else if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}