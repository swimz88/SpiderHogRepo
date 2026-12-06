using UnityEngine;

public class enemySniper : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 150f;

    [Header("Rotation")]
    public float rotationSpeed = 5f;

    [Header("Aiming")]
    public LineRenderer aimLaser;
    public Transform laserOrigin;
    public float aimDuration = 1.5f;
    public float attackCooldown = 2f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float bulletSpawnOffset = 0.8f;

    private Transform player;

    private float aimTimer = 0f;
    private float cooldownTimer = 0f;
    private bool isAiming = false;

    [Header("Line of Sight")]
    public LayerMask sightLayers = ~0;

    void Start()
    {
        playerHealth playerComponent = FindFirstObjectByType<playerHealth>();

        if (playerComponent != null)
        {
            player = playerComponent.transform;
        }

        if (aimLaser != null)
        {
            aimLaser.enabled = false;
            aimLaser.positionCount = 2;
        }
    }

    void Update()
    {
        // Stop aiming and shooting while trapped.
        enemyHealth health = GetComponent<enemyHealth>();

        if (health != null && health.IsTrapped())
        {
            StopAiming();
            return;
        }

        if (player == null)
        {
            return;
        }

        Vector3 directionToPlayer = player.position - transform.position;

        directionToPlayer.y = 0f;

        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > detectionRange || !CanSeePlayer())
        {
            StopAiming();
            return;
        }

        if (directionToPlayer.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        if (!isAiming)
        {
            StartAiming();
        }

        if (isAiming)
        {
            aimTimer -= Time.deltaTime;

            UpdateLaser();

            if (aimTimer <= 0f)
            {
                FinishAiming();
            }
        }
    }

    void StartAiming()
    {
        isAiming = true;
        aimTimer = aimDuration;

        if (aimLaser != null)
        {
            aimLaser.enabled = true;
        }
    }

    void UpdateLaser()
    {
        if (aimLaser == null || laserOrigin == null)
        {
            return;
        }

        CharacterController playerController = player.GetComponent<CharacterController>();

        Vector3 targetPosition = player.position + Vector3.up * 1f;

        if (playerController != null)
        {
            targetPosition = player.transform.TransformPoint(playerController.center);
        }

        aimLaser.SetPosition(0, laserOrigin.position);
        aimLaser.SetPosition(1, targetPosition);
    }

    void FinishAiming()
    {
        StopAiming();

        FireBullet();

        cooldownTimer = attackCooldown;
    }

    void StopAiming()
    {
        isAiming = false;

        if (aimLaser != null)
        {
            aimLaser.enabled = false;
        }
    }

    void FireBullet()
    {
        if (bulletPrefab == null || laserOrigin == null || player == null)
        {
            return;
        }

        // Aim at the player's upper body.
        CharacterController playerController = player.GetComponent<CharacterController>();

        Vector3 targetPosition = player.position + Vector3.up * 1f;

        if (playerController != null)
        {
            targetPosition = player.transform.TransformPoint(playerController.center);
        }

        // Calculate the direction from the Sniper to the player.
        Vector3 direction = (targetPosition - laserOrigin.position).normalized;

        // Spawn slightly in front of the Sniper.
        Vector3 spawnPosition = laserOrigin.position + direction * bulletSpawnOffset;

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.LookRotation(direction));

        // Tell the projectile which direction to travel.
        EnemySniperBullet projectile = bullet.GetComponent<EnemySniperBullet>();

        if (projectile != null)
        {
            projectile.Initialize(direction);
        }
    }

    bool CanSeePlayer()
    {
        if (player == null || laserOrigin == null)
        {
            return false;
        }

        // Aim toward the center of the player's collider.
        CharacterController playerController = player.GetComponent<CharacterController>();

        Vector3 targetPosition = player.position + Vector3.up * 1f;

        if (playerController != null)
        {
            targetPosition = player.TransformPoint(playerController.center);
        }

        Vector3 direction = targetPosition - laserOrigin.position;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
        {
            return true;
        }

        RaycastHit hit;

        // Check what the Sniper sees first.
        if (Physics.Raycast(laserOrigin.position, direction.normalized, out hit, distance + 0.1f, sightLayers, QueryTriggerInteraction.Ignore))
        {
            // Only clear if the first thing hit is the player.
            return hit.collider.GetComponentInParent<playerHealth>() != null;
        }

        return false;
    }
}