using UnityEngine;
using TMPro;

public class goldCounterUI : MonoBehaviour
{
    [Header("References")]
    public playerCurrency currency;
    public TMP_Text goldText;

    void Start()
    {
        if (currency == null)
            currency = FindFirstObjectByType<playerCurrency>();

        UpdateGoldDisplay();
    }

    void Update()
    {
        UpdateGoldDisplay();
    }

    void UpdateGoldDisplay()
    {
        if (currency == null || goldText == null)
            return;

        goldText.text = currency.GetCurrency() + "G";
    }
}