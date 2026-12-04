using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class merchantInventory : MonoBehaviour
{
    [Header("Available Upgrades")]
    public List<UpgradeData> availableUpgrades =
        new List<UpgradeData>();

    [Header("Shop Settings")]
    public int slotCount = 3;

    [Header("Rarity Chances")]
    public float commonChance = 80f;
    public float rareChance = 15f;
    public float legendaryChance = 5f;

    [Header("Current Inventory")]
    [SerializeField]
    private List<UpgradeData> currentInventory = new List<UpgradeData>();
    private bool[] soldOutSlots;

    [Header("Shop UI")]
    public shopItemSlot[] shopSlots;
    public TMP_Text goldText;

    [Header("Player References")]
    public playerCurrency currency;
    public playerUpgrades playerUpgradeSystem;

    [Header("Purchase Feedback")]
    public TMP_Text purchaseFeedback;
    public float feedbackDuration = 2f;

    private float feedbackTimer;

    void Awake()
    {
        if (currency == null)
            currency = FindFirstObjectByType<playerCurrency>();

        if (playerUpgradeSystem == null)
            playerUpgradeSystem = FindFirstObjectByType<playerUpgrades>();
    }

    void Update()
    {
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;

            if (feedbackTimer <= 0f)
            {
                if (purchaseFeedback != null)
                    purchaseFeedback.text = "";
            }
        }
    }

    public void GenerateInventory()
    {
        currentInventory.Clear();
        soldOutSlots = new bool[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            UpgradeRarity rarity = RollRarity();

            UpgradeData selectedUpgrade = SelectUpgrade(rarity);

            currentInventory.Add(selectedUpgrade);

            if (selectedUpgrade != null)
            {
                Debug.Log("Shop Slot " + (i + 1) + ": " + selectedUpgrade.upgradeName + " | " + selectedUpgrade.rarity + " | " + selectedUpgrade.price + "G");
            }
            else
            {
                Debug.Log("Shop Slot " + (i + 1) + " is empty.");
            }
        }

        UpdateShopUI();
        UpdateGoldDisplay();
    }

    UpgradeRarity RollRarity()
    {
        float totalChance = commonChance + rareChance + legendaryChance;

        float roll = Random.Range(0f, totalChance);

        if (roll < commonChance)
            return UpgradeRarity.Common;

        if (roll < commonChance + rareChance)
            return UpgradeRarity.Rare;

        return UpgradeRarity.Legendary;
    }

    UpgradeData SelectUpgrade(UpgradeRarity rarity)
    {
        List<UpgradeData> candidates = new List<UpgradeData>();

        foreach (UpgradeData upgrade in availableUpgrades)
        {
            if (upgrade == null)
                continue;

            if (upgrade.rarity == rarity)
                candidates.Add(upgrade);
        }

        if (candidates.Count == 0)
        {
            foreach (UpgradeData upgrade in availableUpgrades)
            {
                if (upgrade == null)
                    continue;

                candidates.Add(upgrade);
            }
        }

        if (candidates.Count == 0)
            return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    public UpgradeData GetUpgrade(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= currentInventory.Count)
            return null;

        return currentInventory[slotIndex];
    }

    void UpdateShopUI()
    {
        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (shopSlots[i] == null)
                continue;

            if (soldOutSlots != null && i < soldOutSlots.Length && soldOutSlots[i])
            {
                shopSlots[i].DisplaySoldOut();
            }
            else
            {
                UpgradeData upgrade = GetUpgrade(i);

                int slotIndex = i;

                shopSlots[i].DisplayUpgrade(upgrade, () => PurchaseUpgrade(slotIndex));
            }
        }
    }

    // Handles purchasing an upgrade.
    public void PurchaseUpgrade(int slotIndex)
    {
        UpgradeData upgrade = GetUpgrade(slotIndex);

        if (upgrade == null)
            return;

        if (currency == null || playerUpgradeSystem == null)
        {
            Debug.LogError("Merchant is missing player references!");
            return;
        }

        // Check maximum upgrade stacks.
        int currentStacks = playerUpgradeSystem.GetUpgradeStacks(upgrade.upgradeID);

        if (upgrade.maxStacks > 0 && currentStacks >= upgrade.maxStacks)
        {
            ShowFeedback("Maximum stacks reached!", Color.red);

            Debug.Log("Maximum upgrade stacks reached!");
            return;
        }

        // Attempt to spend the player's money.
        if (!currency.TrySpendCurrency(upgrade.price))
        {
            ShowFeedback("Not enough gold!", Color.red);

            Debug.Log("Cannot afford " + upgrade.upgradeName);
            return;
        }

        // Apply the purchased upgrade.
        bool success = playerUpgradeSystem.AddUpgrade(upgrade);

        if (!success)
        {
            // Refund if the upgrade could not be applied.
            currency.AddCurrency(upgrade.price);
            ShowFeedback("Purchase failed!", Color.red);

            Debug.Log("Purchase failed. Money refunded.");
            return;
        }

        Debug.Log("Successfully purchased " + upgrade.upgradeName);

        // Remove the purchased item from this visit.
        currentInventory[slotIndex] = null;
        soldOutSlots[slotIndex] = true;

        UpdateShopUI();
        UpdateGoldDisplay();
        ShowFeedback("Upgrade purchased!", Color.green);
    }

    void UpdateGoldDisplay()
    {
        if (goldText != null && currency != null)
        {
            goldText.text = "Gold: " + currency.GetCurrency() + "G";
        }
    }

    public void ClearInventory()
    {
        currentInventory.Clear();
        soldOutSlots = null;

        UpdateShopUI();

        feedbackTimer = 0f;

        if (purchaseFeedback != null)
            purchaseFeedback.text = "";
    }

    void ShowFeedback(string message, Color color)
    {
        if (purchaseFeedback == null)
            return;

        purchaseFeedback.text = message;
        purchaseFeedback.color = color;

        feedbackTimer = feedbackDuration;
    }
}