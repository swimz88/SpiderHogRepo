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

    [Header("Inferno")]
    public fireballProjectile fireballPrefab;
    public float fireballSpeed = 100f;
    public float fireballLifetime = 5f;

    public float infernoDamageScaling = 0.4f;
    public float infernoRadiusScaling = 0.25f;
    public float infernoCooldownScaling = 0.1f;
    public float infernoMinimumCooldown = 5f;

    private float nextInfernoTime = 0f;

    [Header("Web Snare")]
    public webSnareProjectile webSnarePrefab;
    public float webSnareSpeed = 75f;
    public float webSnareLifetime = 5f;

    public float webSnareRadiusScaling = 0.25f;
    public float webSnareDurationScaling = 0.5f;
    public float webSnareCooldownScaling = 0.1f;
    public float webSnareMinimumCooldown = 3f;

    private float nextWebSnareTime = 0f;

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
        UpdateInferno();
        UpdateWebSnare();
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

    void UpdateInferno()
    {
        int level = upgrades.GetAbilityLevel(UpgradeEffect.Fireball);

        if (level <= 0)
            return;

        if (!Input.GetKeyDown(KeyCode.C))
            return;

        if (Time.time < nextInfernoTime)
        {
            Debug.Log("Inferno is on cooldown!");
            return;
        }

        if (fireballPrefab == null)
        {
            Debug.LogWarning("Fireball prefab is missing!");
            return;
        }

        UpgradeData data = upgrades.GetAbilityData(UpgradeEffect.Fireball);

        if (data == null)
            return;

        float damage = data.effectValue * Mathf.Pow(1f + infernoDamageScaling, level - 1);

        float radius = data.secondaryValue * (1f + (level - 1) * infernoRadiusScaling);

        float cooldown = Mathf.Max(infernoMinimumCooldown, data.cooldown * Mathf.Pow(1f - infernoCooldownScaling, level - 1));

        Vector3 spawnPosition = transform.position + transform.forward * 1.5f + Vector3.up * 0.3f;

        GameObject projectile = Instantiate(fireballPrefab.gameObject, spawnPosition, playerCameraRotation());

        fireballProjectile fireball = projectile.GetComponent<fireballProjectile>();

        fireball.Initialize(
            fireballSpeed,
            damage,
            radius,
            fireballLifetime
        );

        nextInfernoTime = Time.time + cooldown;

        Debug.Log("INFERNO ACTIVATED! Damage: " + damage + " | Radius: " + radius + " | Cooldown: " + cooldown);
    }

    Quaternion playerCameraRotation()
    {
        return Camera.main != null ? Camera.main.transform.rotation : transform.rotation;
    }

    void UpdateWebSnare()
    {
        int level = upgrades.GetAbilityLevel(UpgradeEffect.WebSnare);

        if (level <= 0)
            return;

        if (!Input.GetKeyDown(KeyCode.V))
            return;

        if (Time.time < nextWebSnareTime)
        {
            Debug.Log("Web Snare is on cooldown!");
            return;
        }

        if (webSnarePrefab == null)
        {
            Debug.LogWarning("Web Snare prefab is missing!");
            return;
        }

        UpgradeData data = upgrades.GetAbilityData(UpgradeEffect.WebSnare);

        if (data == null)
            return;

        float duration = data.effectValue * (1f + (level - 1) * webSnareDurationScaling);

        float radius = data.secondaryValue * (1f + (level - 1) * webSnareRadiusScaling);

        float cooldown = Mathf.Max(webSnareMinimumCooldown, data.cooldown * Mathf.Pow(1f - webSnareCooldownScaling, level - 1));

        Camera cam = Camera.main;

        if (cam == null)
            return;

        Vector3 spawnPosition = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;

        GameObject projectile = Instantiate(webSnarePrefab.gameObject, spawnPosition, cam.transform.rotation);

        webSnareProjectile web = projectile.GetComponent<webSnareProjectile>();

        if (web == null)
        {
            Destroy(projectile);
            return;
        }

        web.Initialize(
            webSnareSpeed,
            duration,
            radius,
            webSnareLifetime
        );

        nextWebSnareTime = Time.time + cooldown;

        Debug.Log("WEB SNARE ACTIVATED! Duration: " + duration + " | Radius: " + radius + " | Cooldown: " + cooldown);
    }
}