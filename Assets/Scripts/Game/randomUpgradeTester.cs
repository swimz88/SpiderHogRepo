using UnityEngine;
using System.Collections.Generic;

public class randomUpgradeTester : MonoBehaviour
{
    [Header("References")]
    public merchantInventory inventory;
    public playerUpgrades upgrades;

    void Start()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<merchantInventory>();

        if (upgrades == null)
            upgrades = FindFirstObjectByType<playerUpgrades>();
    }

    void Update()
    {
        // Editor-only testing shortcut.
        #if UNITY_EDITOR

        if (Input.GetKeyDown(KeyCode.F8))
        {
            GiveRandomUpgrade();
        }

        #endif
    }

    void GiveRandomUpgrade()
    {
        if (inventory == null || upgrades == null)
        {
            Debug.LogWarning("Upgrade tester references missing!");
            return;
        }

        List<UpgradeData> available = new List<UpgradeData>();

        foreach (UpgradeData upgrade in inventory.availableUpgrades)
        {
            if (upgrade != null)
                available.Add(upgrade);
        }

        // Try random upgrades until one can be purchased.
        while (available.Count > 0)
        {
            int index = Random.Range(0, available.Count);

            UpgradeData selected = available[index];

            available.RemoveAt(index);

            if (upgrades.AddUpgrade(selected))
            {
                Debug.Log("DEBUG UPGRADE: " + selected.upgradeName + " | Stack: " + upgrades.GetUpgradeStacks(selected.upgradeID));

                return;
            }
        }

        Debug.Log("No available upgrades could be added!");
    }
}