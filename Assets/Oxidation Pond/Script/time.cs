using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startTime = 30f; // countdown start time (in seconds)
    private float currentTime;
    private bool isRunning = false;

    [Header("UI References")]
    private TextMeshProUGUI timerText;

    void Awake()
    {
        // Grab TMP text from children of this Canvas
        timerText = GetComponentInChildren<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        // Reset timer when Canvas becomes active
        currentTime = startTime;
        isRunning = true;
        UpdateTimerUI();
    }

    void OnDisable()
    {
        // Stop timer when Canvas is disabled
        isRunning = false;
    }

    void Update()
    {
        if (!isRunning) return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;

            if (currentTime < 0)
                currentTime = 0;

            UpdateTimerUI();
        }
        else
        {
            isRunning = false; // stop when finished
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        // Format like 00:30
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
