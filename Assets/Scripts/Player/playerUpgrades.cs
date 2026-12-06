using UnityEngine;
using System.Collections.Generic;

public class playerUpgrades : MonoBehaviour
{
    // Tracks how many times each upgrade has been purchased.
    private Dictionary<string, int> upgradeStacks = new Dictionary<string, int>();

    // Tracks permanent upgrade bonuses.
    private Dictionary<UpgradeEffect, float> permanentBonuses = new Dictionary<UpgradeEffect, float>();

    // Tracks legendary ability levels.
    private Dictionary<UpgradeEffect, int> abilityLevels = new Dictionary<UpgradeEffect, int>();

    // Stores the original data for unlocked abilities.
    private Dictionary<UpgradeEffect, UpgradeData> abilityData = new Dictionary<UpgradeEffect, UpgradeData>();

    // Stores active temporary upgrades.
    private class TemporaryUpgrade
    {
        public UpgradeEffect effect;
        public float value;
        public float remainingTime;
    }

    private List<TemporaryUpgrade> temporaryUpgrades = new List<TemporaryUpgrade>();

    void Update()
    {

        UpdateTemporaryUpgrades();
    }

    // Called when the player purchases an upgrade.
    public bool AddUpgrade(UpgradeData upgrade)
    {
        if (upgrade == null)
            return false;

        string id = upgrade.upgradeID;

        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("Upgrade is missing an ID!");
            return false;
        }

        // Check maximum purchase limit.
        int currentStacks = GetUpgradeStacks(id);

        if (upgrade.maxStacks > 0 && currentStacks >= upgrade.maxStacks)
        {
            Debug.Log("Maximum stacks reached: " + upgrade.upgradeName);
            return false;
        }

        // Record purchase.
        upgradeStacks[id] = currentStacks + 1;

        switch (upgrade.category)
        {
            case UpgradeCategory.PermanentStat:

                AddPermanentBonus(upgrade.effect, upgrade.effectValue);
                break;

            case UpgradeCategory.TemporaryStat:

                AddTemporaryUpgrade(upgrade);
                break;

            case UpgradeCategory.Instant:

                ApplyInstantUpgrade(upgrade);
                break;

            case UpgradeCategory.LegendaryAbility:

                AddLegendaryAbility(upgrade);
                break;
        }

        Debug.Log("Purchased " + upgrade.upgradeName + " | Stack: " + upgradeStacks[id]);

        return true;
    }

    // Adds permanent stat bonuses.
    void AddPermanentBonus(UpgradeEffect effect, float value)
    {
        if (!permanentBonuses.ContainsKey(effect))
        {
            permanentBonuses.Add(effect, 0f);
        }

        permanentBonuses[effect] += value;

        if (effect == UpgradeEffect.MaxHealth)
        {
            playerHealth health = GetComponent<playerHealth>();

            if (health != null)
            {
                health.IncreaseMaxHealth(value);
            }
        }
    }

    // Adds a temporary upgrade.
    void AddTemporaryUpgrade(UpgradeData upgrade)
    {
        // Check whether this upgrade is already active.
        foreach (TemporaryUpgrade temp in temporaryUpgrades)
        {
            if (temp.effect == upgrade.effect)
            {
                // Extend the existing timer.
                temp.remainingTime += upgrade.duration;

                Debug.Log(upgrade.upgradeName + " duration extended! Remaining time: " + temp.remainingTime);

                return;
            }
        }

        // Create a new temporary upgrade.
        TemporaryUpgrade newUpgrade = new TemporaryUpgrade();

        newUpgrade.effect = upgrade.effect;
        newUpgrade.value = upgrade.effectValue;
        newUpgrade.remainingTime = upgrade.duration;

        temporaryUpgrades.Add(newUpgrade);

        Debug.Log(upgrade.upgradeName + " activated for " + upgrade.duration + " seconds.");
    }

    // Handles instant upgrades such as healing.
    void ApplyInstantUpgrade(UpgradeData upgrade)
    {
        if (upgrade.effect == UpgradeEffect.Heal)
        {
            playerHealth health = GetComponent<playerHealth>();

            if (health != null)
            {
                health.Heal(upgrade.effectValue);
            }
        }
    }

    // Unlocks or improves legendary abilities.
    void AddLegendaryAbility(UpgradeData upgrade)
    {
        UpgradeEffect effect = upgrade.effect;

        if (!abilityLevels.ContainsKey(effect))
        {
            abilityLevels.Add(effect, 0);
        }

        abilityLevels[effect]++;

        abilityData[effect] = upgrade;

        Debug.Log("Legendary ability: " + upgrade.upgradeName + " | Level: " + abilityLevels[effect]);
    }

    // Updates temporary upgrade timers.
    void UpdateTemporaryUpgrades()
    {
        for (int i = temporaryUpgrades.Count - 1; i >= 0; i--)
        {
            temporaryUpgrades[i].remainingTime -= Time.deltaTime;

            if (temporaryUpgrades[i].remainingTime <= 0f)
            {
                Debug.Log("Temporary upgrade expired: " + temporaryUpgrades[i].effect);

                temporaryUpgrades.RemoveAt(i);
            }
        }
    }

    // Returns the number of times an upgrade was purchased.
    public int GetUpgradeStacks(string id)
    {
        if (upgradeStacks.TryGetValue(id, out int stacks))
            return stacks;

        return 0;
    }

    // Returns the combined permanent and temporary bonus.
    public float GetEffectBonus(UpgradeEffect effect)
    {
        float total = 0f;

        if (permanentBonuses.TryGetValue(effect, out float permanent))
        {
            total += permanent;
        }

        foreach (TemporaryUpgrade upgrade in temporaryUpgrades)
        {
            if (upgrade.effect == effect)
            {
                total += upgrade.value;
            }
        }

        return total;
    }

    // Returns the level of a legendary ability.
    public int GetAbilityLevel(UpgradeEffect effect)
    {
        if (abilityLevels.TryGetValue(effect, out int level))
            return level;

        return 0;
    }

    // Returns the data associated with an unlocked ability.
    public UpgradeData GetAbilityData(UpgradeEffect effect)
    {
        if (abilityData.TryGetValue(effect, out UpgradeData data))
            return data;

        return null;
    }

    // Checks whether an ability is unlocked.
    public bool HasAbility(UpgradeEffect effect)
    {
        return GetAbilityLevel(effect) > 0;
    }

    // Clears all upgrades when starting a completely new run.
    public void ResetForNewRun()
    {
        upgradeStacks.Clear();
        permanentBonuses.Clear();
        abilityLevels.Clear();
        abilityData.Clear();
        temporaryUpgrades.Clear();

        Debug.Log("All player upgrades have been reset.");
    }

    public int GetTotalUpgradesPurchased()
    {
        int total = 0;

        foreach (int stacks in upgradeStacks.Values)
        {
            total += stacks;
        }

        return total;
    }
}