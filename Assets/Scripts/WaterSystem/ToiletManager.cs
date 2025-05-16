using UnityEngine;
using System;
using System.IO;

public class ToiletManager : MonoBehaviour
{
    [Header("Toilet Settings")]
    public string fixtureType = "Toilet";
    public float waterPerUse = 6.0f;
    public string roomName = "Bathroom";
    public float flushDurationRealSeconds = 6f;

    [Header("Components")]
    public WaterLogger waterLogger;
    public AudioSource flushSound;

    // Runtime state
    private bool isFlushing = false;
    private float flushTimer = 0f;
    private DateTime gameFlushStartTime;
    private string currentTriggerSource;
    private string currentTriggeredBy;

    void Update()
    {
        // Manual test trigger (optional)
        if (Input.GetKeyDown(KeyCode.F) && !isFlushing)
        {
            StartFlush("Manual", "Key F");
        }

        if (isFlushing)
        {
            flushTimer += Time.deltaTime;

            if (flushTimer >= flushDurationRealSeconds)
            {
                EndFlush();
            }
        }
    }

    public void StartFlush(string triggerSource, string triggeredBy)
    {
        if (isFlushing) return;

        isFlushing = true;
        flushTimer = 0f;

        gameFlushStartTime = TimeManager.Instance.GetGameTime(); // <-- in-game time
        currentTriggerSource = triggerSource;
        currentTriggeredBy = triggeredBy;

        if (flushSound != null) flushSound.Play();

        Debug.Log($"[Toilet] Flushing started by {triggeredBy} at {gameFlushStartTime}");
    }

    private void EndFlush()
    {
        isFlushing = false;

        DateTime gameFlushEndTime = TimeManager.Instance.GetGameTime(); // <-- in-game time

        if (waterLogger != null)
        {
            waterLogger.LogFlush(
                fixtureType,
                roomName,
                waterPerUse,
                currentTriggerSource,
                currentTriggeredBy,
                gameFlushStartTime,
                gameFlushEndTime
            );
        }

        Debug.Log($"[Toilet] Flushing ended for {currentTriggeredBy}. Water used: {waterPerUse}L");
    }

    // External trigger (e.g. player walks near)
    public void TryFlushFromPlayer(string playerName)
    {
        if (!isFlushing)
        {
            StartFlush("Player", playerName);
        }
    }
}