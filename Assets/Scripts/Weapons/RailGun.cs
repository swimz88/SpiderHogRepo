using UnityEngine;

public class RailGun : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public RailgunBullet bulletPrefab;
    public Transform bulletSpawnPoint;

    [Header("Weapon Stats")]
    public float gunRange = 1000f;
    public float gunDamage = 50f;

    public float fireCooldown = 1f;
    private float nextFireTime = 0f;

    private float currentCooldownDuration = 1f;

    private Ray rayGun;

    private playerUpgrades upgrades;

    void Start()
    {
        // Find the upgrade system on the player.
        upgrades = GetComponentInParent<playerUpgrades>();
    }

    void Update()
    {
        rayGun = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            float cooldownReduction = upgrades != null ? upgrades.GetEffectBonus(UpgradeEffect.FireCooldown) : 0f;

        float effectiveCooldown = Mathf.Max(0.1f, fireCooldown * (1f - cooldownReduction));

        currentCooldownDuration = effectiveCooldown;
        nextFireTime = Time.time + effectiveCooldown;

            RaycastHit hit;

            Vector3 endPoint = rayGun.GetPoint(gunRange);

            if (Physics.Raycast(rayGun, out hit, gunRange))
            {
                Debug.Log(hit.collider.gameObject.name);

                endPoint = hit.point;

                enemyHealth targetHealth = hit.collider.GetComponentInParent<enemyHealth>();

                if (targetHealth != null)
                {
                    float damageBonus = 0f;

                    if (upgrades != null)
                    {
                        damageBonus = upgrades.GetEffectBonus(UpgradeEffect.Damage);
                    }

                    float finalDamage = gunDamage * (1f + damageBonus);

                    targetHealth.TakeDamage(finalDamage);

                    Debug.Log("Final Railgun Damage: " + finalDamage);
                }
            }

            RailgunBullet bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);

            bullet.Initialize(endPoint);
        }
    }

    public bool IsReloading()
    {
        return Time.time < nextFireTime;
    }

    public float GetReloadProgress()
    {
        if (!IsReloading())
            return 1f;

        float remainingTime = nextFireTime - Time.time;

        return Mathf.Clamp01(1f - (remainingTime / currentCooldownDuration));
    }
}
