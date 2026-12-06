using UnityEngine;
using TMPro;

public class roundTimerUI : MonoBehaviour
{
    [Header("References")]
    public waveManager wave;
    public TMP_Text timerText;

    void Start()
    {
        if (wave == null)
            wave = FindFirstObjectByType<waveManager>();
    }

    void Update()
    {
        if (wave == null || timerText == null)
            return;

        if (wave.IsWaveActive())
        {
            UpdateTimer(wave.GetWaveTimeRemaining(), "");

            timerText.color = new Color32(178, 178, 178, 255);
        }
        else if (wave.IsOnBreak())
        {
            UpdateTimer(wave.GetBreakTimeRemaining(), "NEXT WAVE IN ");

            timerText.color = Color.yellow;
        }
        else
        {
            timerText.text = "GAME OVER";
        }
    }

    void UpdateTimer(float time, string label)
    {
        time = Mathf.Max(0f, time);

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        timerText.text = label + "" + minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}