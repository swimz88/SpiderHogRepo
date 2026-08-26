using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 12f;

    [Header("Gravity")]
    public float gravity = -20f;
    private float verticalVelocity;

    [Header("Jumping")]
    public float jumpHeight = 3f;

    [Header("Air Dash")]
    public float airDashSpeed = 25f;
    public Transform playerCamera;
    private bool hasAirDashed = false;

    [Header("Momentum")]
    public float acceleration = 35f;
    public float momentumDecay = 4f;
    public float groundStopDeceleration = 10f;

    [Header("Air Control")]
    public float airControl = 5f;
    public float airDirChangeDeceleration = 20f;

    [Header("Ground Pound")]
    public float groundPoundSpeed = 35f;
    private bool hasGroundPounded = false;
    public float groundPoundHorizontalSpeed = 0.5f;

    private Vector3 horizontalVelocity;

    private CharacterController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 inputDirection = transform.right * horizontal + transform.forward * vertical;

        if (inputDirection.magnitude > 1f)
        {
            inputDirection.Normalize();
        }

        bool isMoving = inputDirection.magnitude > 0.01f;

        bool isMovingForward = vertical > 0f;

        bool isSprinting = Input.GetKey(KeyCode.LeftControl) && isMovingForward;

        // Ground movement
        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

        Vector3 targetVelocity = inputDirection * targetSpeed;

        // If the player is grounded, normal movement input controls velocity.
        if (controller.isGrounded)
        {
            if (isMoving)
            {
                // If we have boosted sprint momentum, slowly decay it back toward regular sprint speed.
                if (isSprinting && horizontalVelocity.magnitude > sprintSpeed)
                {
                    float newSpeed = Mathf.MoveTowards(horizontalVelocity.magnitude, sprintSpeed, momentumDecay * Time.deltaTime);

                    horizontalVelocity = inputDirection.normalized * newSpeed;
                }
                else
                {
                    // Normal walking / sprinting acceleration.
                    horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);
                }
            }
            else
            {
                // On the ground, releasing movement stops horizontal movement gradually.
                horizontalVelocity = Vector3.Lerp(horizontalVelocity, Vector3.zero, groundStopDeceleration * Time.deltaTime);
                if (horizontalVelocity.magnitude < 1f)
                {
                    horizontalVelocity = Vector3.zero;
                }
            }
        }
        else
        {
            if (isMoving)
            {
                Vector3 desiredDirection = inputDirection.normalized;
                float currentSpeed = horizontalVelocity.magnitude;

                if (currentSpeed > 0.01f)
                {
                    Vector3 currentDirection = horizontalVelocity.normalized;

                    float directionDot = Vector3.Dot(currentDirection, desiredDirection);

                    // Player is trying to move mostly opposite to their current momentum.
                    if (directionDot < .9f)
                    {
                        // Slow down in a straight line
                        currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, airDirChangeDeceleration * Time.deltaTime);

                        horizontalVelocity = currentDirection * currentSpeed;
                    }
                    else
                    {
                        // For smaller direction changes, gently steer the existing momentum.
                        Vector3 newDirection = Vector3.Slerp(currentDirection, desiredDirection, airControl * Time.deltaTime);

                        horizontalVelocity = newDirection * currentSpeed;
                    }
                }
                else
                {
                    // Current momentum has been cancelled, so movement can begin in the new direction.
                    horizontalVelocity = desiredDirection * walkSpeed;
                }
            }

        }

        // Grounded / gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
            hasAirDashed = false;
            hasGroundPounded = false;
        }

        // Jump / air dash
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (controller.isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            else if (!hasAirDashed)
            {
                Vector3 dashDirection = playerCamera.forward.normalized;
                Vector3 flatDashDirection = new Vector3(dashDirection.x, 0f, dashDirection.z);

                // Give every dash a strong horizontal burst
                if (flatDashDirection.magnitude > 0.01f)
                {
                    flatDashDirection.Normalize();

                    horizontalVelocity = flatDashDirection * airDashSpeed;
                }

                verticalVelocity += dashDirection.y * airDashSpeed;

                hasAirDashed = true;
            }
        }

        //Ground Pound
        if (Input.GetKeyDown(KeyCode.LeftShift) && !controller.isGrounded && !hasGroundPounded)
        {
            verticalVelocity = -groundPoundSpeed;
            horizontalVelocity *= groundPoundHorizontalSpeed;
            hasGroundPounded = true;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Final movement
        Vector3 finalMovement = horizontalVelocity;
        finalMovement.y = verticalVelocity;

        CollisionFlags collisionFlags = controller.Move(finalMovement * Time.deltaTime);

        // Stop upward velocity if the player hits their head.
        if ((collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ignore floor and ceiling collisions.
        if (Mathf.Abs(hit.normal.y) > 0.5f)
        {
            return;
        }

        // Remove only the part of our horizontal velocity that is pushing into the wall.
        Vector3 horizontalNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;

        float velocityIntoWall = Vector3.Dot(horizontalVelocity, horizontalNormal);

        if (velocityIntoWall < 0f)
        {
            horizontalVelocity -= horizontalNormal * velocityIntoWall;
        }
    }
}
