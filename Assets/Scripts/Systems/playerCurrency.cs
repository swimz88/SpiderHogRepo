using UnityEngine;

using UnityEngine;

public class playerCurrency : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private int startingCurrency = 50;
    [SerializeField] private int currentCurrency;

    [Header("Run Statistics")]
    private int totalCurrencyEarned = 0;

    void Awake()
    {
        currentCurrency = startingCurrency;
        totalCurrencyEarned = 0;
    }

    public int GetCurrency()
    {
        return currentCurrency;
    }

    public int GetTotalCurrencyEarned()
    {
        return totalCurrencyEarned;
    }

    public void AddCurrency(int amount)
    {
        if (amount <= 0)
            return;

        currentCurrency += amount;
        totalCurrencyEarned += amount;

        Debug.Log("Earned $" + amount + ". Total earned: $" + totalCurrencyEarned + ". Current balance: $" + currentCurrency);
    }

    public bool TrySpendCurrency(int amount)
    {
        if (amount <= 0 || currentCurrency < amount)
        {
            Debug.Log("Not enough money!");
            return false;
        }

        currentCurrency -= amount;

        Debug.Log("Spent $" + amount + ". Remaining balance: $" + currentCurrency);

        return true;
    }

    public void ResetCurrency()
    {
        currentCurrency = startingCurrency;
        totalCurrencyEarned = 0;

        Debug.Log("Currency reset to $" + currentCurrency);
    }
}