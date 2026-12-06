using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class gameOverUI : MonoBehaviour
{
    [Header("References")]
    public GameObject gameOverPanel;

    [Header("Statistics Text")]
    public TMP_Text waveStats;
    public TMP_Text killStats;
    public TMP_Text fallStats;
    public TMP_Text goldStats;
    public TMP_Text upgradeStats;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "mainMenu";

    private waveManager wave;
    private playerCurrency currency;
    private playerUpgrades upgrades;

    void Start()
    {
        wave = FindFirstObjectByType<waveManager>();
        currency = FindFirstObjectByType<playerCurrency>();
        upgrades = FindFirstObjectByType<playerUpgrades>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (wave != null)
        {
            waveStats.text = "Wave Reached: " + wave.GetCurrentWave();

            killStats.text = "Enemies Eliminated: " + wave.GetTotalEnemiesKilled();

            fallStats.text = "Times Fallen: " + wave.GetTotalPlayerFalls();
        }

        if (currency != null)
        {
            goldStats.text = "Gold Earned: " + currency.GetTotalCurrencyEarned() + "G";
        }

        if (upgrades != null)
        {
            upgradeStats.text = "Upgrades Purchased: " + upgrades.GetTotalUpgradesPurchased();
        }

        Debug.Log("Game Over statistics displayed!");
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}