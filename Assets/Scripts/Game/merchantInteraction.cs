using UnityEngine;
using TMPro;

public class merchantInteraction : MonoBehaviour
{
    [Header("Merchant Settings")]
    public merchantManager merchant;
    public float interactionDistance = 2f;

    [Header("Shop UI")]
    public GameObject merchantShop;
    public GameObject merchantPrompt;
    public GameObject crosshair;
    public TMP_Text goldText;

    [Header("Player References")]
    public Transform player;
    public playerMovement movement;
    public playerGrapple grapple;
    public RailGun railgun;
    public MonoBehaviour cameraLook;
    public playerCurrency currency;
    public playerHealth health;

    private bool shopOpen = false;

    void Start()
    {
        merchantShop.SetActive(false);
        merchantPrompt.SetActive(false);
    }

    void Update()
    {
        GameObject activeMerchant = merchant.GetActiveMerchant();

        bool canInteract = health.CanInteract();

        bool inRange = activeMerchant != null && Vector3.Distance(player.position, activeMerchant.transform.position) <= interactionDistance;

        // Close the shop if the merchant leaves,
        // the player moves out of range or dies.
        if (shopOpen && (!inRange || !canInteract))
        {
            CloseShop();
        }

        merchantPrompt.SetActive(inRange && canInteract && !shopOpen);

        // Open or close the shop using E.
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (shopOpen)
            {
                CloseShop();
            }
            else if (inRange && canInteract)
            {
                OpenShop();
            }
        }

        // Keep the displayed gold balance updated.
        if (shopOpen)
        {
            goldText.text = "Gold: " + currency.GetCurrency() + "G";
        }
    }

    void OpenShop()
    {
        shopOpen = true;

        merchantShop.SetActive(true);
        merchantPrompt.SetActive(false);
        crosshair.SetActive(false);

        grapple.CancelGrapple();
        movement.ResetMovementState();

        SetPlayerControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Merchant shop opened.");
    }

    void CloseShop()
    {
        shopOpen = false;

        merchantShop.SetActive(false);
        crosshair.SetActive(health.CanInteract());

        // Only restore controls if the player
        // is alive and not respawning.
        if (health.CanInteract())
        {
            SetPlayerControls(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log("Merchant shop closed.");
    }

    void SetPlayerControls(bool controlsEnabled)
    {
        movement.enabled = controlsEnabled;
        grapple.enabled = controlsEnabled;
        railgun.enabled = controlsEnabled;

        if (cameraLook != null)
        {
            cameraLook.enabled = controlsEnabled;
        }
    }
}
