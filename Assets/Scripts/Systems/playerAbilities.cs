using UnityEngine;
using System.Collections.Generic;

public class playerAbilities : MonoBehaviour
{
    private playerUpgrades upgrades;
    private playerHealth health;

    [Header("Thunderfield")]
    public float thunderfieldRadiusScaling = 0.25f;
    public float thunderfieldCooldownScaling = 0.1f;
    public float thunderfieldMinimumCooldown = 0.5f;

    private float nextThunderfieldTime = 0f;

    void Start()
    {
        upgrades = GetComponent<playerUpgrades>();
        health = GetComponent<playerHealth>();
    }

    void Update()
    {
        if (upgrades == null || health == null)
            return;

        if (!health.CanInteract())
            return;

        UpdateThunderfield();
    }

    void UpdateThunderfield()
    {
        int level = upgrades.GetAbilityLevel(UpgradeEffect.ElectricAura);

        if (level <= 0)
            return;

        UpgradeData data = upgrades.GetAbilityData(UpgradeEffect.ElectricAura);

        if (data == null)
            return;

        if (Time.time < nextThunderfieldTime)
            return;

        float damage = data.effectValue * level;

        float radius = data.secondaryValue * (1f + (level - 1) * thunderfieldRadiusScaling);

        float cooldown = Mathf.Max(thunderfieldMinimumCooldown, data.cooldown * Mathf.Pow(1f - thunderfieldCooldownScaling, level - 1));

        nextThunderfieldTime = Time.time + cooldown;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        HashSet<enemyHealth> damagedEnemies = new HashSet<enemyHealth>();

        foreach (Collider hit in hits)
        {
            enemyHealth enemy = hit.GetComponentInParent<enemyHealth>();

            if (enemy == null)
                continue;

            if (damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }

        Debug.Log("Thunderfield! Damage: " + damage + " | Radius: " + radius + " | Cooldown: " + cooldown);
    }
}