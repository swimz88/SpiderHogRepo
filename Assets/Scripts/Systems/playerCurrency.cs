using UnityEngine;

public class playerCurrency : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private int startingCurrency = 0;
    [SerializeField] private int currentCurrency;

    void Awake()
    {
        currentCurrency = startingCurrency;
    }

    // Returns the player's current money.
    public int GetCurrency()
    {
        return currentCurrency;
    }

    // Adds money to the player's balance.
    public void AddCurrency(int amount)
    {
        if (amount <= 0)
            return;

        currentCurrency += amount;

        Debug.Log("Earned $" + amount +
                  ". Current balance: $" + currentCurrency);
    }

    // Attempts to purchase something.
    // Returns false if the player cannot afford it.
    public bool TrySpendCurrency(int amount)
    {
        if (amount <= 0 || currentCurrency < amount)
        {
            Debug.Log("Not enough money!");
            return false;
        }

        currentCurrency -= amount;

        Debug.Log("Spent $" + amount +
                  ". Remaining balance: $" + currentCurrency);

        return true;
    }

    // Resets money when a new run begins.
    public void ResetCurrency()
    {
        currentCurrency = startingCurrency;

        Debug.Log("Currency reset to $" + currentCurrency);
    }
}