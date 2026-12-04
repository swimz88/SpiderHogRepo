using UnityEngine;

public class enemyContactDamage : MonoBehaviour
{
    [Header("Contact Damage")]
    public float damage = 10f;
    public float damageCooldown = 0.5f;

    [Header("Detection")]
    public float contactRadius = 1.6f;
    public float contactHeight = 1.5f;

    private float damageTimer = 0f;

    private Transform player;
    private playerHealth health;

    void Start()
    {
        // Find the player's health component.
        health = FindFirstObjectByType<playerHealth>();

        if (health != null)
        {
            player = health.transform;
        }
    }

    void Update()
    {
        if (damageTimer > 0f)
        {
            damageTimer -= Time.deltaTime;
        }

        if (player == null || health == null)
        {
            return;
        }

        // Ignore height differences so the check works
        // around the enemy's sides.
        Vector3 enemyPosition = transform.position;
        Vector3 playerPosition = player.position;

        // Check horizontal distance.
        Vector3 horizontalDifference = playerPosition - enemyPosition;

        horizontalDifference.y = 0f;

        float horizontalDistance = horizontalDifference.magnitude;

        // Check vertical distance separately.
        CharacterController enemyController = GetComponent<CharacterController>();
        CharacterController playerController = player.GetComponent<CharacterController>();

        Vector3 enemyCenter = transform.position;
        Vector3 playerCenter = player.position;

        if (enemyController != null)
        {
            enemyCenter = transform.TransformPoint(enemyController.center);
        }

        if (playerController != null)
        {
            playerCenter = player.TransformPoint(playerController.center);
        }

        float enemyHalfHeight = enemyController.height / 2f;
        float playerHalfHeight = playerController.height / 2f;

        float enemyTop = enemyCenter.y + enemyHalfHeight;
        float enemyBottom = enemyCenter.y - enemyHalfHeight;

        float playerTop = playerCenter.y + playerHalfHeight;
        float playerBottom = playerCenter.y - playerHalfHeight;

        // Calculate the gap between the two vertical collision ranges.
        float verticalDistance = Mathf.Max(0f, Mathf.Max(enemyBottom - playerTop, playerBottom - enemyTop));

        // Only deal damage if the player is close enough
        // horizontally AND vertically.
        if (horizontalDistance <= contactRadius && verticalDistance <= contactHeight && damageTimer <= 0f)
        {
            health.TakeDamage(damage);
            damageTimer = damageCooldown;
        }
    }
}
