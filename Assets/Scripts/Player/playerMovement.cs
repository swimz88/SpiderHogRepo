using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public playerGrapple grapple;

    [Header("Ground Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 12f;
    public float acceleration = 35f;
    public float groundStopDeceleration = 10f;

    [Header("Ground Momentum")]
    public float momentumDecay = 4f;
    public float groundMomentumTurnControl = 5f;
    public float groundDirChangeDeceleration = 30f;
    public float groundMomentumTurnThreshold = 0.4f;

    [Header("Jumping")]
    public float jumpHeight = 8f;
    public float gravity = -20f;

    [Header("Air Dash")]
    public float airDashSpeed = 40f;

    [Header("Air Control")]
    public float airAcceleration = 4f;

    [Header("Ground Pound")]
    public float groundPoundSpeed = 75f;
    public float groundPoundHorizontalSpeed = 0.5f;

    private CharacterController controller;
    private playerUpgrades upgrades;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    private bool hasAirDashed = false;
    private bool hasGroundPounded = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        upgrades = GetComponent<playerUpgrades>();

        if (grapple == null)
        {
            grapple = GetComponent<playerGrapple>();
        }
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;
        bool isGrappling = grapple != null && grapple.IsGrappling();

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 inputDirection = transform.right * horizontal + transform.forward * vertical;

        inputDirection = Vector3.ClampMagnitude(inputDirection, 1f);

        bool isMoving = inputDirection.sqrMagnitude > 0.0001f;

        bool isSprinting = Input.GetKey(KeyCode.LeftControl) && vertical > 0f;

        // NORMAL MOVEMENT
        // While grappling, WASD cannot change our momentum.
        if (!isGrappling)
        {
            if (isGrounded)
            {
                HandleGroundMovement(inputDirection, isMoving, isSprinting);
            }
            else
            {
                HandleAirMovement(inputDirection);
            }
        }

        // RESET AIRBORNE ABILITIES ON LANDING
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
            hasAirDashed = false;
            hasGroundPounded = false;
        }

        // JUMP / AIR DASH
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            else if (!hasAirDashed)
            {
                PerformAirDash();
            }
        }

        // GROUND POUND
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isGrounded && !hasGroundPounded)
        {
            verticalVelocity = -groundPoundSpeed;

            horizontalVelocity *= groundPoundHorizontalSpeed;

            hasGroundPounded = true;
        }

        // GRAVITY
        verticalVelocity += gravity * Time.deltaTime;

        // FINAL MOVEMENT
        Vector3 finalVelocity = horizontalVelocity;
        finalVelocity.y = verticalVelocity;

        CollisionFlags collisionFlags = controller.Move(finalVelocity * Time.deltaTime);

        if ((collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }

    void HandleGroundMovement(Vector3 inputDirection, bool isMoving, bool isSprinting)
    {
        float speedBonus = upgrades != null ? upgrades.GetEffectBonus(UpgradeEffect.MovementSpeed) : 0f;

        float effectiveWalkSpeed = walkSpeed * (1f + speedBonus);
        float effectiveSprintSpeed = sprintSpeed * (1f + speedBonus);

        float targetSpeed = isSprinting ? effectiveSprintSpeed : effectiveWalkSpeed;

        Vector3 targetVelocity = inputDirection * targetSpeed;

        if (!isMoving)
        {
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, Vector3.zero, groundStopDeceleration * Time.deltaTime);

            if (horizontalVelocity.magnitude < 1f)
            {
                horizontalVelocity = Vector3.zero;
            }

            return;
        }

        if (isSprinting && horizontalVelocity.magnitude > effectiveSprintSpeed)
        {
            float currentSpeed = horizontalVelocity.magnitude;

            Vector3 currentDirection = horizontalVelocity.normalized;
            Vector3 desiredDirection = inputDirection.normalized;

            float directionDot = Vector3.Dot(currentDirection, desiredDirection);

            if (directionDot < groundMomentumTurnThreshold)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, effectiveSprintSpeed, groundDirChangeDeceleration * Time.deltaTime);

                horizontalVelocity = currentDirection * currentSpeed;
            }
            else
            {
                Vector3 newDirection = Vector3.Slerp(currentDirection, desiredDirection, groundMomentumTurnControl * Time.deltaTime);

                currentSpeed = Mathf.MoveTowards(currentSpeed, effectiveSprintSpeed, momentumDecay * Time.deltaTime);

                horizontalVelocity = newDirection * currentSpeed;
            }
        }
        else
        {
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);
        }
    }

    void HandleAirMovement(Vector3 inputDirection)
    {
        if (inputDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float speedBonus = upgrades != null ? upgrades.GetEffectBonus(UpgradeEffect.MovementSpeed) : 0f;

        float effectiveWalkSpeed = walkSpeed * (1f + speedBonus);

        Vector3 desiredDirection = inputDirection.normalized;

        float currentSpeed = horizontalVelocity.magnitude;

        if (currentSpeed < 0.01f)
        {
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desiredDirection * effectiveWalkSpeed, airAcceleration * Time.deltaTime);

            return;
        }

        Vector3 currentDirection = horizontalVelocity.normalized;

        float directionDot = Vector3.Dot(currentDirection, desiredDirection);

        if (directionDot > 0.9f)
        {
            return;
        }

        Vector3 targetVelocity = desiredDirection * effectiveWalkSpeed;

        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, airAcceleration * Time.deltaTime);
    }

    void PerformAirDash()
    {
        Vector3 dashDirection = playerCamera.forward.normalized;

        Vector3 flatDashDirection = new Vector3(dashDirection.x, 0f, dashDirection.z);

        if (flatDashDirection.sqrMagnitude > 0.0001f)
        {
            flatDashDirection.Normalize();

            horizontalVelocity = flatDashDirection * airDashSpeed;
        }

        // Looking up or down affects the vertical dash.
        verticalVelocity += dashDirection.y * airDashSpeed;

        hasAirDashed = true;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ignore floor and ceiling collisions.
        if (Mathf.Abs(hit.normal.y) > 0.5f)
        {
            return;
        }

        Vector3 horizontalNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;

        float velocityIntoWall = Vector3.Dot(horizontalVelocity, horizontalNormal);

        if (velocityIntoWall < 0f)
        {
            horizontalVelocity -= horizontalNormal * velocityIntoWall;
        }
    }

    // These methods are used by playerGrapple.cs.

    public Vector3 GetVelocity()
    {
        Vector3 velocity = horizontalVelocity;
        velocity.y = verticalVelocity;

        return velocity;
    }

    public void SetVelocity(Vector3 velocity)
    {
        horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        verticalVelocity = velocity.y;
    }

    public void MovePlayer(Vector3 movement)
    {
        controller.Move(movement);
    }

    public void ResetMovementState()
    {
        horizontalVelocity = Vector3.zero;
        verticalVelocity = -2f;

        hasAirDashed = false;
        hasGroundPounded = false;
    }
}