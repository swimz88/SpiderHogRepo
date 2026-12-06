using UnityEngine;
using UnityEngine.UI;

public class healthBarUI : MonoBehaviour
{
    [Header("References")]
    public playerHealth player;
    public Image healthFill;

    void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<playerHealth>();

        UpdateHealthBar();
    }

    void Update()
    {
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (player == null || healthFill == null)
            return;

        float healthPercentage = player.GetCurrentHealth() / player.maxHealth;

        healthFill.fillAmount = Mathf.Clamp01(healthPercentage);
    }
}