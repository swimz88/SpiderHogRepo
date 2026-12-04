using UnityEngine;

public class enemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Fall Death")]
    public float deathHeight = 0f;

    private float currentHealth;
    private bool isDead = false;

    [Header("Kill Rewards")]
    public int killReward = 10;
    private playerCurrency currency;

    void Start()
    {
        currentHealth = maxHealth;
        currency = FindFirstObjectByType<playerCurrency>();
    }

    void Update()
    {
        if (isDead)
            return;

        if (transform.position.y < deathHeight)
        {
            Die();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage.");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " died.");

        // Give the player their kill reward.
        if (currency != null)
        {
            currency.AddCurrency(killReward);
        }

        // Notify the Wave Manager.
        waveManager manager = FindFirstObjectByType<waveManager>();

        if (manager != null)
        {
            manager.EnemyKilled();
        }

        Destroy(gameObject);
    }
}