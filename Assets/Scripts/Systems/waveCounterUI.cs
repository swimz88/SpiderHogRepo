using UnityEngine;
using TMPro;

public class waveCounterUI : MonoBehaviour
{
    [Header("References")]
    public waveManager wave;
    public TMP_Text waveText;
    public TMP_Text enemiesText;

    void Start()
    {
        if (wave == null)
            wave = FindFirstObjectByType<waveManager>();

        UpdateDisplay();
    }

    void Update()
    {
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (wave == null)
            return;

        if (waveText != null)
        {
            waveText.text = "WAVE " + wave.currentWave.ToString("00");
        }

        if (enemiesText != null)
        {
            enemiesText.text = "ENEMIES REMAINING: " + wave.enemiesAlive.ToString("00");
        }
    }
}
