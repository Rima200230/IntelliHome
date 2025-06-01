using UnityEngine;
using System;
using System.IO;

public class ToiletManager : MonoBehaviour
{
    [Header("Toilet Settings")]

    // Type of fixture for logging
    public string fixtureType = "Toilet";

    // Liters of water used per flush
    public float waterPerUse = 6.0f;

    // Name of the room where this fixture is located
    public string roomName = "Bathroom";

    // Real-time duration of a flush
    public float flushDurationRealSeconds = 6f;

    [Header("Components")]

     // References to visual/audio components
    public WaterLogger waterLogger;
    public AudioSource flushSound;

    // Whether the toilet is currently flushing
    private bool isFlushing = false;

     // Timer to track flush duration
    private float flushTimer = 0f;

    // In-game time when flush started
    private DateTime gameFlushStartTime;

    // Who/what triggered the flush (Player, Manual)
    private string currentTriggerSource;

    // Name of the player or source that triggered it
    private string currentTriggeredBy;

    void Update()
    {
        // Manual test flush using keyboard input (only for testing in Editor)
        if (Input.GetKeyDown(KeyCode.F) && !isFlushing)
        {
            StartFlush("Manual", "Key F");
        }

        // Handle ongoing flush and check for completion
        if (isFlushing)
        {
            flushTimer += Time.deltaTime;

            if (flushTimer >= flushDurationRealSeconds)
            {
                EndFlush(); // Finish flushing when duration is met
            }
        }
    }

    // Starts the flushing process
    public void StartFlush(string triggerSource, string triggeredBy)
    {
        if (isFlushing) return; // Prevent overlapping flushes

        isFlushing = true;
        flushTimer = 0f;

        gameFlushStartTime = TimeManager.Instance.GetGameTime(); // Capture in-game start time
        currentTriggerSource = triggerSource;
        currentTriggeredBy = triggeredBy;

        if (flushSound != null) flushSound.Play(); // Play flush sound if assigned

        Debug.Log($"[Toilet] Flushing started by {triggeredBy} at {gameFlushStartTime}");
    }

    // Ends the flushing process and logs the water usage
    private void EndFlush()
    {
        isFlushing = false;

        DateTime gameFlushEndTime = TimeManager.Instance.GetGameTime(); // Capture in-game end time

        if (waterLogger != null)
        {
            // Log the water usage for this flush event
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