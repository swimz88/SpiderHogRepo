using UnityEngine;
using System.Collections.Generic;

public class upgradeBarUI : MonoBehaviour
{
    [Header("References")]
    public playerUpgrades upgrades;
    public merchantInventory inventory;
    public upgradeSlotUI slotPrefab;

    private class UpgradeSlotEntry
    {
        public UpgradeData upgrade;
        public upgradeSlotUI slot;
        public int lastStacks = -1;
    }

    private List<UpgradeSlotEntry> slots = new List<UpgradeSlotEntry>();

    void Start()
    {
        if (upgrades == null)
            upgrades = FindFirstObjectByType<playerUpgrades>();

        if (inventory == null)
            inventory = FindFirstObjectByType<merchantInventory>();

        if (upgrades == null || inventory == null || slotPrefab == null)
        {
            Debug.LogError("Upgrade Bar UI is missing references!");
            return;
        }

        CreateUpgradeSlots();
    }

    void CreateUpgradeSlots()
    {
        foreach (UpgradeData upgrade in inventory.availableUpgrades)
        {
            if (upgrade == null || string.IsNullOrEmpty(upgrade.upgradeID))
                continue;

            UpgradeSlotEntry entry = new UpgradeSlotEntry();

            entry.upgrade = upgrade;

            entry.slot = Instantiate(slotPrefab, transform);

            entry.slot.UpdateSlot(upgrade, 0);

            slots.Add(entry);
        }

        Debug.Log("Upgrade HUD created with " + slots.Count + " upgrades.");
    }

    void Update()
    {
        if (upgrades == null)
            return;

        foreach (UpgradeSlotEntry entry in slots)
        {
            int stacks = upgrades.GetUpgradeStacks(entry.upgrade.upgradeID);

            if (stacks != entry.lastStacks)
            {
                entry.lastStacks = stacks;

                entry.slot.UpdateSlot(entry.upgrade, stacks);
            }
        }
    }
}