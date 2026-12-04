using UnityEngine;

public class EnemySniperBullet : MonoBehaviour
{
    [Header("Projectile")]
    public float speed = 60f;
    public float damage = 25f;
    public float lifetime = 5f;

    [Header("Collision")]
    public LayerMask hitLayers = ~0;

    private Vector3 moveDirection;

    public void Initialize(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    void Start()
    {
        // Automatically destroy the projectile
        // if it hasn't hit anything after 5 seconds.
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;

        // Check the entire distance the bullet will
        // travel this frame to prevent missed hits.
        RaycastHit hit;

        if (Physics.Raycast(transform.position, moveDirection, out hit, moveDistance, hitLayers, QueryTriggerInteraction.Ignore))
        {
            playerHealth health = hit.collider.GetComponentInParent<playerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            // Destroy the bullet when it hits anything.
            Destroy(gameObject);
            return;
        }

        // No collision: move forward.
        transform.position += moveDirection * moveDistance;
    }

}
