using UnityEngine;
using System.Collections;

public class playerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Fall Detection")]
    public float deathHeight = 0f;

    [Header("Respawn")]
    public Transform respawnPoint;
    public float respawnDelay = 5f;
    public float respawnInvulnerability = 2f;

    [Header("References")]
    public playerMovement movement;
    public playerGrapple grapple;
    public RailGun railgun;
    public MonoBehaviour cameraLook;

    private float currentHealth;
    private bool isDead = false;
    private bool isRespawning = false;
    private float respawnInvulnerabilityTimer = 0f;
    private float phaseDashInvulnerabilityTimer = 0f;

    private CharacterController controller;

    private Vector3 initialSpawnPosition;
    private Quaternion initialSpawnRotation;

    void Start()
    {
        currentHealth = maxHealth;

        controller = GetComponent<CharacterController>();

        if (movement == null)
            movement = GetComponent<playerMovement>();

        if (grapple == null)
            grapple = GetComponent<playerGrapple>();

        if (railgun == null)
            railgun = GetComponentInChildren<RailGun>(true);

        // Save the original spawn as a fallback.
        initialSpawnPosition = transform.position;
        initialSpawnRotation = transform.rotation;
    }

    void Update()
    {
        if (isDead || isRespawning)
            return;

        // Update respawn invulnerability.
        if (respawnInvulnerabilityTimer > 0f)
        {
            respawnInvulnerabilityTimer -= Time.deltaTime;
        }

        // Update Phase Dash invulnerability.
        if (phaseDashInvulnerabilityTimer > 0f)
        {
            phaseDashInvulnerabilityTimer -= Time.deltaTime;
        }

        // Falling triggers a respawn, not death.
        if (transform.position.y < deathHeight)
        {
            StartCoroutine(RespawnPlayer());
            return;
        }

        // Temporary damage testing.
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10f);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || isRespawning || respawnInvulnerabilityTimer > 0f || phaseDashInvulnerabilityTimer > 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        Debug.Log("Player took " + damage + " damage. Health: " + currentHealth);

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

        Debug.Log("Player died!");

        waveManager manager = FindFirstObjectByType<waveManager>();

        if (manager != null)
        {
            manager.GameOver();
        }
        else
        {
            DisableForGameOver();
        }
    }

    IEnumerator RespawnPlayer()
    {
        isRespawning = true;

        waveManager manager = FindFirstObjectByType<waveManager>();

        if (manager != null)
        {
            manager.RegisterPlayerFall();
        }

        Debug.Log("Player fell! Respawning in " + respawnDelay + " seconds.");

        SetPlayerControls(false);

        if (controller != null)
            controller.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        // Don't respawn if the run ended during the countdown.
        if (isDead)
            yield break;

        Vector3 destination = respawnPoint != null ? respawnPoint.position : initialSpawnPosition;

        Quaternion destinationRotation = respawnPoint != null ? respawnPoint.rotation : initialSpawnRotation;

        transform.SetPositionAndRotation(destination, destinationRotation);

        if (movement != null)
            movement.ResetMovementState();

        if (controller != null)
            controller.enabled = true;

        isRespawning = false;

        respawnInvulnerabilityTimer = respawnInvulnerability;

        SetPlayerControls(true);

        Debug.Log("Player respawned!");
    }

    void SetPlayerControls(bool enabled)
    {
        if (!enabled && grapple != null)
            grapple.CancelGrapple();

        if (movement != null)
            movement.enabled = enabled;

        if (grapple != null)
            grapple.enabled = enabled;

        if (railgun != null)
            railgun.enabled = enabled;

        if (cameraLook != null)
            cameraLook.enabled = enabled;
    }

    public void DisableForGameOver()
    {
        isDead = true;

        SetPlayerControls(false);

        if (controller != null)
            controller.enabled = false;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool CanInteract()
    {
        return !isDead && !isRespawning;
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        Debug.Log("Player healed! Health: " + currentHealth);
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (amount <= 0f)
            return;

        maxHealth += amount;
        currentHealth += amount;

        Debug.Log("Maximum health increased to " + maxHealth + ". Current health: " + currentHealth);
    }

    public void ActivatePhaseDash(float duration)
    {
        if (isDead || isRespawning || duration <= 0f)
            return;

        phaseDashInvulnerabilityTimer = Mathf.Max(phaseDashInvulnerabilityTimer, duration);

        Debug.Log("PHASE DASH! Invulnerable for " + duration + " seconds.");
    }
}