using UnityEngine;
using System;

public class SinkManager : MonoBehaviour
{
    [Header("Sink Settings")]

    // Type of fixture (left sink, right sink, sink or shower)
    public string fixtureType = "Sink_left";

    // Water consumption rate in liters per second (game time)
    public float waterPerSecond = 0.04f;

    // Name of the room where this fixture is located
    public string roomName = "Bathroom";

    // Who/what triggered the fixture
    public string triggerSource = "Player";

    public float maxAllowedWaterLiters = 30f;           // warning for usage
    public double longRunningWarningSeconds = 180.0;    // warn after 3 in-game minutes
    private bool longRunWarningIssued = false;


    [Header("Components")]

    // References to visual/audio components
    public AudioSource runningWaterSound;
    public ParticleSystem waterParticles;
    public WaterLogger waterLogger;
    public FixtureStatusLogger fixtureStatusLogger;

    // Flags to track sink state
    private bool isRunning = false;
    private bool waitingToStop = false;

    // Timestamp for when the sink started running
    private DateTime usageStartTime;

    // Player name who triggered the sink
    private string triggeredBy = "";

    // Is the player currently in the trigger zone?
    private bool playerInZone = false;

    // Minimum sink/shower usage duration in game seconds before it can stop
    public double minGameDurationSeconds = 60.0;

    [Header("Warning Cooldown Settings")]
    public float warningCooldownRealSeconds = 60f;
    private float lastWarningTime = -999f;

    //[Header("Logging Settings")]

    //status log interval ingame time
    //public double statusLogIntervalInGameSeconds = 60.0;
    //private DateTime lastStatusLogTime = DateTime.MinValue;

    void Update()
    {
        // If sink is running and waiting to stop, check if minimum duration has passed
        if (isRunning)
        {
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            TimeSpan elapsed = currentGameTime - usageStartTime;

            if (!longRunWarningIssued && elapsed.TotalSeconds >= longRunningWarningSeconds)
            {
                string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
                WarningManager.Instance?.ShowWarning($"{timestamp}: {fixtureType} in {roomName} has been running for more than {longRunningWarningSeconds} seconds. Please check.");
                longRunWarningIssued = true;
            }

            if (!longRunWarningIssued && elapsed.TotalSeconds >= longRunningWarningSeconds)
            {
                if (Time.time - lastWarningTime >= warningCooldownRealSeconds)
                {
                    string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
                    WarningManager.Instance?.ShowWarning($"{timestamp}: {fixtureType} in {roomName} has been running for more than {longRunningWarningSeconds} seconds. Please check.");
                
                    longRunWarningIssued = true;
                    lastWarningTime = Time.time;
                }
            }


            // Periodic status logging (ON)
            /*if ((currentGameTime - lastStatusLogTime).TotalSeconds >= statusLogIntervalInGameSeconds)
            {
                if (fixtureStatusLogger != null)
                {
                    fixtureStatusLogger.LogStatus(fixtureType, roomName, "STILL ON", currentGameTime);
                    lastStatusLogTime = currentGameTime;
                }
            }*/

            //Stop check
            if (waitingToStop && elapsed.TotalSeconds >= minGameDurationSeconds)
            {
                StopSink(currentGameTime, elapsed.TotalSeconds);
            }
        }
    }

    // Starts the sink (called when player enters)
    public void StartSink(string playerName)
    {
        if (isRunning || waitingToStop || playerInZone) return;

        isRunning = true;
        playerInZone = true;
        triggeredBy = playerName;
        usageStartTime = TimeManager.Instance.gameTime;
        //lastStatusLogTime = usageStartTime;

        //Log ON immediately when sink starts
        if (fixtureStatusLogger != null)
        {
            fixtureStatusLogger.LogStatus(fixtureType, roomName, "ON", usageStartTime);
        }


        if (runningWaterSound != null) runningWaterSound.Play();
        if (waterParticles != null) waterParticles.Play();

        Debug.Log($"[Sink] Started by {triggeredBy} at game time {usageStartTime}");
    }

    // Called when the player exits the sink trigger zone
    public void OnPlayerExit()
    {
        playerInZone = false;

        DateTime currentGameTime = TimeManager.Instance.GetGameTime();
        TimeSpan elapsed = currentGameTime - usageStartTime;

        // Stop immediately if the sink has been running long enough, otherwise wait
        if (isRunning && elapsed.TotalSeconds >= minGameDurationSeconds)
        {
            StopSink(currentGameTime, elapsed.TotalSeconds);
        }
        else if (isRunning)
        {
            waitingToStop = true;
        }
    }

    // Stops the sink and logs usage data
    private void StopSink(DateTime endTime, double elapsedGameSeconds)
    {
        if (!isRunning) return;

        // Stop effects
        if (runningWaterSound != null) runningWaterSound.Stop();
        if (waterParticles != null) waterParticles.Stop();

        //Calculate water usage and round to 1 decimal place
        float waterUsed = Mathf.Round((float)(elapsedGameSeconds * waterPerSecond) * 10f) / 10f;

        if (waterUsed >= maxAllowedWaterLiters)
        {
            if (Time.time - lastWarningTime >= warningCooldownRealSeconds)
            {
                string timestamp = endTime.ToString("dd.MM.yyyy HH:mm:ss");
                WarningManager.Instance?.ShowWarning($"{timestamp}: High water usage detected: {waterUsed}L in {roomName} {fixtureType}.");
                lastWarningTime = Time.time;
            }
        }

        // Log the usage
        if (waterLogger != null)
        {
            waterLogger.LogFlush(fixtureType, roomName, waterUsed, triggerSource, triggeredBy, usageStartTime, endTime);
        }

        //Log OFF immediately when sink stops
        if (fixtureStatusLogger != null)
        {
            fixtureStatusLogger.LogStatus(fixtureType, roomName, "OFF", endTime);
        }

        Debug.Log($"[Sink] Stopped for {triggeredBy} | Duration: {elapsedGameSeconds:F2} game seconds | Water: {waterUsed}L");

        // Reset state
        isRunning = false;
        waitingToStop = false;
        triggeredBy = "";
        longRunWarningIssued = false;
    }

    // Check if a player is currently in the sink/shower area
    public bool IsPlayerInZone()
    {
        return playerInZone;
    }
}