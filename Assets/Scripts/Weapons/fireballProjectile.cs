using UnityEngine;
using System.Collections.Generic;

public class fireballProjectile : MonoBehaviour
{
    private float speed;
    private float damage;
    private float explosionRadius;
    private float lifetime;

    private bool hasExploded = false;

    public void Initialize(
        float projectileSpeed,
        float projectileDamage,
        float radius, 
        float projectileLifetime)
    {
        speed = projectileSpeed;
        damage = projectileDamage;
        explosionRadius = radius;
        lifetime = projectileLifetime;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasExploded)
            return;

        // Ignore the player.
        if (other.transform.root == transform.root)
            return;

        Explode();
    }

    void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);

        HashSet<enemyHealth> damagedEnemies = new HashSet<enemyHealth>();

        foreach (Collider hit in hits)
        {
            enemyHealth enemy = hit.GetComponentInParent<enemyHealth>();

            if (enemy == null || !damagedEnemies.Add(enemy))
                continue;

            enemy.TakeDamage(damage);
        }

        Debug.Log("INFERNO EXPLOSION! Damage: " + damage + " | Radius: " + explosionRadius);

        Destroy(gameObject);
    }
}