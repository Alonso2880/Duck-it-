using UnityEngine;
using TMPro;
using System;


public class MapCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI countdownText2;

    private float remainingTime = 12 * 60 * 60;

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(0, remainingTime);
        }

        TimeSpan time = TimeSpan.FromSeconds(remainingTime);

        countdownText.text = string.Format(
            "NEW MAP IN: {0}H {1:00}' {2:00}\"",
            (int)time.TotalHours,
            time.Minutes,
            time.Seconds
        );

     countdownText2.text = string.Format(
    "NEW MAP IN: {0}H {1:00}' {2:00}\"",
    (int)time.TotalHours,
    time.Minutes,
    time.Seconds
);
    }
}
