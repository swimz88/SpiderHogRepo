using UnityEngine;
using TMPro;

public class merchantManager : MonoBehaviour
{
    [Header("Merchant Settings")]
    public GameObject merchantPrefab;
    public Transform merchantSpawnPoints;
    public float merchantDuration = 30f;

    [Header("Merchant UI")]
    public TMP_Text merchantNotif;
    public TMP_Text merchantCountdown;
    public float notificationDuration = 3f;

    private GameObject activeMerchant;

    private float waveElapsed;
    private float randomArrivalTime;
    private float merchantTimer;
    private float notificationTimer;

    private bool waveActive = false;
    private bool merchantSpawned = false;

    [Header("Merchant Inventory")]
    public merchantInventory inventory;

    void Awake()
    {
        if (merchantNotif != null)
            merchantNotif.gameObject.SetActive(false);

        if (merchantCountdown != null)
            merchantCountdown.gameObject.SetActive(false);
    }

    void Update()
    {
        // Update the notification timer.
        if (notificationTimer > 0f)
        {
            notificationTimer -= Time.deltaTime;

            if (notificationTimer <= 0f)
            {
                if (merchantNotif != null)
                    merchantNotif.gameObject.SetActive(false);
            }
        }

        if (!waveActive)
            return;

        waveElapsed += Time.deltaTime;

        // Spawn the merchant at the selected time.
        if (!merchantSpawned && waveElapsed >= randomArrivalTime)
        {
            SpawnMerchant();
        }

        // Update the merchant countdown.
        if (merchantSpawned && activeMerchant != null)
        {
            merchantTimer -= Time.deltaTime;

            if (merchantCountdown != null)
            {
                merchantCountdown.text = "Merchant leaves in: " + Mathf.CeilToInt(Mathf.Max(0f, merchantTimer)) + "s";
            }

            if (merchantTimer <= 0f)
            {
                DespawnMerchant();
            }
        }
    }

    public void BeginWave(float waveDuration)
    {
        EndWave();

        waveActive = true;
        waveElapsed = 0f;
        merchantSpawned = false;

        float latestArrivalTime = Mathf.Max(0f, waveDuration - merchantDuration);

        randomArrivalTime = Random.Range(0f, latestArrivalTime);

        Debug.Log("Merchant arrival scheduled for " + randomArrivalTime.ToString("F1") + " seconds into the wave.");
    }

    void SpawnMerchant()
    {
        if (merchantSpawned)
            return;

        if (merchantPrefab == null)
        {
            Debug.LogWarning("Merchant prefab is missing!");
            return;
        }

        if (merchantSpawnPoints == null || merchantSpawnPoints.childCount == 0)
        {
            Debug.LogWarning("No merchant spawn points assigned!");
            return;
        }

        int randomIndex = Random.Range(0, merchantSpawnPoints.childCount);

        Transform spawnPoint = merchantSpawnPoints.GetChild(randomIndex);

        activeMerchant = Instantiate(merchantPrefab, spawnPoint.position, spawnPoint.rotation);

        merchantSpawned = true;
        merchantTimer = merchantDuration;

        if (inventory != null)
        {
            inventory.GenerateInventory();
        }

        ShowNotification("MERCHANT HAS ARRIVED!");

        if (merchantCountdown != null)
        {
            merchantCountdown.text = "Merchant leaves in: " + Mathf.CeilToInt(merchantTimer) + "s";

            merchantCountdown.gameObject.SetActive(true);
        }

        Debug.Log("MERCHANT HAS ARRIVED!");
    }

    void DespawnMerchant()
    {
        if (activeMerchant != null)
        {
            Destroy(activeMerchant);
            activeMerchant = null;
        }

        if (merchantCountdown != null)
            merchantCountdown.gameObject.SetActive(false);

        if (inventory != null)
        {
            inventory.ClearInventory();
        }

        ShowNotification("MERCHANT HAS LEFT!");

        Debug.Log("MERCHANT HAS LEFT!");
    }

    void ShowNotification(string message)
    {
        if (merchantNotif == null)
            return;

        merchantNotif.text = message;
        merchantNotif.gameObject.SetActive(true);

        notificationTimer = notificationDuration;
    }

    public void EndWave()
    {
        waveActive = false;
        notificationTimer = 0f;

        if (activeMerchant != null)
        {
            Destroy(activeMerchant);
            activeMerchant = null;
        }

        if (merchantNotif != null)
            merchantNotif.gameObject.SetActive(false);

        if (merchantCountdown != null)
            merchantCountdown.gameObject.SetActive(false);

        if (inventory != null)
        {
            inventory.ClearInventory();
        }
    }

    public GameObject GetActiveMerchant()
    {
        return activeMerchant;
    }
}