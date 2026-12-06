using UnityEngine;

public class enemyWander : MonoBehaviour
{
    [Header("Wandering")]
    public float moveSpeed = 2f;
    public float directionChangeTime = 2f;

    [Header("Chasing")]
    public float detectionRadius = 8f;
    public float loseInterestRadius = 12f;
    public float chaseSpeed = 6f;

    [Header("Gravity")]
    public float gravity = -20f;

    [Header("Edge Detection")]
    public float edgeCheckDistance = 1.2f;
    public float edgeRayHeight = 0.5f;
    public float edgeRayLength = 2f;
    public LayerMask groundLayers;

    private CharacterController controller;
    private Transform player;

    private Vector3 moveDirection;
    private float directionTimer;
    private float verticalVelocity;

    private bool isChasing = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        playerHealth playerComponent = FindFirstObjectByType<playerHealth>();

        if (playerComponent != null)
        {
            player = playerComponent.transform;
        }

        ChooseNewDirection();
    }

    void Update()
    {

        // Stop enemy movement while trapped.
        enemyHealth health = GetComponent<enemyHealth>();

        if (health != null && health.IsTrapped())
        {
            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

            return;
        }
        // Determine whether we should chase the player.
        if (player != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;

            float distanceToPlayer = toPlayer.magnitude;

            if (!isChasing && distanceToPlayer <= detectionRadius)
            {
                isChasing = true;
            }
            else if (isChasing && distanceToPlayer >= loseInterestRadius)
            {
                isChasing = false;
                ChooseNewDirection();
            }
        }

        float currentSpeed = moveSpeed;

        if (isChasing && player != null)
        {
            // Move toward the player while chasing.
            moveDirection = player.position - transform.position;
            moveDirection.y = 0f;

            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                moveDirection.Normalize();
            }

            currentSpeed = chaseSpeed;
        }
        else
        {
            // Continue normal wandering.
            directionTimer -= Time.deltaTime;

            if (directionTimer <= 0f)
            {
                ChooseNewDirection();
            }
        }

        // Check whether there is ground ahead.
        Vector3 rayOrigin = transform.position + moveDirection * edgeCheckDistance + Vector3.up * edgeRayHeight;

        bool groundAhead = Physics.Raycast(rayOrigin, Vector3.down, edgeRayLength, groundLayers, QueryTriggerInteraction.Ignore);

        if (!groundAhead && controller.isGrounded)
        {
            if (isChasing)
            {
                // Stop chasing at the edge.
                // The enemy can resume if the player moves
                // somewhere it can safely approach.
                moveDirection = Vector3.zero;
            }
            else
            {
                ChooseNewDirection();
            }
        }

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Movement
        Vector3 movement = moveDirection * currentSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    void ChooseNewDirection()
    {
        float randomAngle = Random.Range(0f, 360f);

        moveDirection = new Vector3(Mathf.Sin(randomAngle), 0f, Mathf.Cos(randomAngle));

        directionTimer = directionChangeTime;
    }
}