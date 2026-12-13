using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class HorseMovement : MonoBehaviour
{
    [Header("Acceleration and Deceleration")]
    public float maxSpeed = 12f;
    public float acceleration = 9f;
    public float deceleration = 12f;

    [Header("Front Hoof Steering")]
    public float maxSteerAngle = 25f;
    public float steerSpeed = 185f;
    public float turnResponsiveness = 7f;
    public float minSpeedToTurn = 0.5f; // Prevents spinning on the spot like a tank

    [Header("Animation Thresholds")]
    public float idleSpeedThreshold = 0.15f;
    public float turnAngleThreshold = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float x;
    private float y;
    private float currentSteerAngle;
    private float previousSpeed;

    // Cached hashes avoid string lookups every FixedUpdate
    private static readonly int ForwardSpeedHash = Animator.StringToHash("ForwardSpeed");
    private static readonly int IsTurningHash = Animator.StringToHash("IsTurning");
    private static readonly int IsAcceleratingHash = Animator.StringToHash("IsAccelerating");
    private static readonly int IsDeceleratingHash = Animator.StringToHash("IsDecelerating");

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        previousSpeed = rb.linearVelocity.magnitude;
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        Move();
        UpdateAnimator();
    }

    void Move()
    {
        Vector2 upVector = transform.up;

        // Turn the hoofs toward horizontal input
        float targetSteerAngle = -x * maxSteerAngle;
        currentSteerAngle = Mathf.MoveTowards(
            currentSteerAngle,
            targetSteerAngle,
            steerSpeed * Time.fixedDeltaTime
        );

        // Direction the hoofs are pointing (in world 2D space)
        Vector2 steerDirection = Quaternion.Euler(0f, 0f, currentSteerAngle) * upVector;

        // Accelerate/decelerate along the steered direction
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, upVector);
        float targetSpeed = y * maxSpeed;
        float rate = Mathf.Abs(y) > 0.01f ? acceleration : deceleration;

        float currentSteeredSpeed = Vector2.Dot(rb.linearVelocity, steerDirection);
        float newSteeredSpeed = Mathf.MoveTowards(
            currentSteeredSpeed,
            targetSpeed,
            rate * Time.fixedDeltaTime
        );

        rb.linearVelocity = steerDirection * newSteeredSpeed;

        // Rotate body based on steering angle and movement speed (reversing flips turn sign)
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / Mathf.Max(minSpeedToTurn, 0.01f));
        float reverseSign = forwardSpeed >= -0.05f ? 1f : -1f;
        float desiredAngularVelocity = currentSteerAngle * turnResponsiveness * speedFactor * reverseSign;

        rb.angularVelocity = Mathf.Lerp(
            rb.angularVelocity,
            desiredAngularVelocity,
            10f * Time.fixedDeltaTime
        );
    }

    void UpdateAnimator()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, transform.up);
        float speedDelta = currentSpeed - previousSpeed;

        bool hasInput = Mathf.Abs(y) > 0.01f;
        bool isReversing = forwardSpeed < -idleSpeedThreshold && y < -0.01f;

        bool isAccelerating = hasInput && !isReversing && (speedDelta > 0.005f || currentSpeed < idleSpeedThreshold);
        bool isDecelerating = currentSpeed > idleSpeedThreshold && (
            (!hasInput && speedDelta < -0.005f) ||
            (hasInput && Mathf.Sign(y) != Mathf.Sign(forwardSpeed) && Mathf.Abs(forwardSpeed) > idleSpeedThreshold)
        );

        // Flip sprite for left turn when moving above minimum turn speed
        bool canTurn = currentSpeed >= minSpeedToTurn;
        bool isTurning = canTurn && Mathf.Abs(currentSteerAngle) >= turnAngleThreshold;

        if (isTurning)
        {
            spriteRenderer.flipX = currentSteerAngle > turnAngleThreshold;
        }
        else if (Mathf.Abs(x) < 0.05f)
        {
            // Reset flip when steering returns near center so idle/forward animations stay unflipped
            spriteRenderer.flipX = false;
        }

        animator.SetFloat(ForwardSpeedHash, forwardSpeed);
        animator.SetBool(IsTurningHash, isTurning);
        animator.SetBool(IsAcceleratingHash, isAccelerating);
        animator.SetBool(IsDeceleratingHash, isDecelerating);

        previousSpeed = currentSpeed;
    }
}