using UnityEngine;
using System.Collections.Generic;

public class enemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Fall Death")]
    public float deathHeight = 0f;

    private float currentHealth;
    private bool isDead = false;

    [Header("Web Snare")]
    private float webSnareTimer = 0f;

    public bool IsTrapped()
    {
        return webSnareTimer > 0f;
    }

    public void ApplyWebSnare(float duration)
    {
        if (isDead || duration <= 0f)
            return;

        // Keep whichever trap duration is longer.
        webSnareTimer = Mathf.Max(webSnareTimer, duration);

        Debug.Log(gameObject.name + " trapped for " + webSnareTimer + " seconds!");
    }

    [Header("Kill Rewards")]
    public int killReward = 10;
    private playerCurrency currency;

    private playerHealth playerHP;
    private playerUpgrades upgrades;

    void Start()
    {
        currentHealth = maxHealth;
        currency = FindFirstObjectByType<playerCurrency>();

        playerHP = FindFirstObjectByType<playerHealth>();
        upgrades = FindFirstObjectByType<playerUpgrades>();
    }

    void Update()
    {
        if (isDead)
            return;

        if (transform.position.y < deathHeight)
        {
            Die();
        }

        // Update Web Snare duration.
        if (webSnareTimer > 0f)
        {
            webSnareTimer -= Time.deltaTime;

            if (webSnareTimer <= 0f)
            {
                webSnareTimer = 0f;
                Debug.Log(gameObject.name + " is no longer trapped!");
            }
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
        ApplyBloodlust();
        ApplyChainReaction();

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

    void ApplyBloodlust()
    {
        if (upgrades == null || playerHP == null)
            return;

        int level = upgrades.GetAbilityLevel(UpgradeEffect.Vampirism);

        if (level <= 0)
            return;

        UpgradeData data = upgrades.GetAbilityData(UpgradeEffect.Vampirism);

        if (data == null)
            return;

        float healAmount = data.effectValue * level;

        playerHP.Heal(healAmount);

        Debug.Log("Bloodlust! Healing: " + healAmount);
    }

    void ApplyChainReaction()
    {
        if (upgrades == null)
            return;

        int level = upgrades.GetAbilityLevel(UpgradeEffect.DeathExplosion);

        if (level <= 0)
            return;

        UpgradeData data = upgrades.GetAbilityData(UpgradeEffect.DeathExplosion);

        if (data == null)
            return;

        float damage = data.effectValue * level;

        float radius = data.secondaryValue * (1f + (level - 1) * 0.25f);

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        HashSet<enemyHealth> damagedEnemies = new HashSet<enemyHealth>();

        foreach (Collider hit in hits)
        {
            enemyHealth enemy = hit.GetComponentInParent<enemyHealth>();

            if (enemy == null || enemy == this)
                continue;

            if (damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }

        Debug.Log("Chain Reaction! Damage: " + damage + " | Radius: " + radius);
    }
}