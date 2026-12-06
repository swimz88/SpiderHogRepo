using UnityEngine;

public class webSnareProjectile : MonoBehaviour
{
    private float speed;
    private float trapDuration;
    private float trapRadius;
    private float lifetime;

    private bool hasImpacted = false;

    public void Initialize(
        float projectileSpeed,
        float duration,
        float radius,
        float projectileLifetime)
    {
        speed = projectileSpeed;
        trapDuration = duration;
        trapRadius = radius;
        lifetime = projectileLifetime;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (hasImpacted)
            return;

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasImpacted)
            return;

        // Ignore the player.
        if (other.GetComponentInParent<playerHealth>() != null)
            return;

        Impact();
    }

    void Impact()
    {
        if (hasImpacted)
            return;

        hasImpacted = true;

        Collider[] hits = Physics.OverlapSphere(transform.position, trapRadius);

        foreach (Collider hit in hits)
        {
            enemyHealth enemy = hit.GetComponentInParent<enemyHealth>();

            if (enemy == null)
                continue;

            enemy.ApplyWebSnare(trapDuration);
        }

        Debug.Log("WEB SNARE! Duration: " + trapDuration + " | Radius: " + trapRadius);

        Destroy(gameObject);
    }
}