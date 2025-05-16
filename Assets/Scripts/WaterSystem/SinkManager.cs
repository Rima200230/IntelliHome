using UnityEngine;
using System;

public class SinkManager : MonoBehaviour
{
    public string fixtureType = "Sink_left";
    public float waterPerSecond = 0.2f;
    public string roomName = "Bathroom";
    public string triggerSource = "Player";

    public AudioSource runningWaterSound;
    public ParticleSystem waterParticles;
    public WaterLogger waterLogger;

    private bool isRunning = false;
    private bool waitingToStop = false;

    private DateTime usageStartTime;
    private string triggeredBy = "";
    private bool playerInZone = false;

    public double minGameDurationSeconds = 60.0; // 60 seconds in game time

    void Update()
    {
        if (isRunning)
        {
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            TimeSpan elapsed = currentGameTime - usageStartTime;

            if (waitingToStop && elapsed.TotalSeconds >= minGameDurationSeconds)
            {
                StopSink(currentGameTime, elapsed.TotalSeconds);
            }
        }
    }

    public void StartSink(string playerName)
    {
        if (isRunning || waitingToStop || playerInZone) return;

        isRunning = true;
        playerInZone = true;
        triggeredBy = playerName;
        usageStartTime = TimeManager.Instance.gameTime;

        if (runningWaterSound != null) runningWaterSound.Play();
        if (waterParticles != null) waterParticles.Play();

        Debug.Log($"[Sink] Started by {triggeredBy} at game time {usageStartTime}");
    }

    public void OnPlayerExit()
    {
        playerInZone = false;

        DateTime currentGameTime = TimeManager.Instance.GetGameTime();
        TimeSpan elapsed = currentGameTime - usageStartTime;

        if (isRunning && elapsed.TotalSeconds >= minGameDurationSeconds)
        {
            StopSink(currentGameTime, elapsed.TotalSeconds);
        }
        else if (isRunning)
        {
            waitingToStop = true;
        }
    }

    private void StopSink(DateTime endTime, double elapsedGameSeconds)
    {
        if (!isRunning) return;

        if (runningWaterSound != null) runningWaterSound.Stop();
        if (waterParticles != null) waterParticles.Stop();

        float waterUsed = Mathf.Round((float)(elapsedGameSeconds * waterPerSecond) * 10f) / 10f;

        if (waterLogger != null)
        {
            waterLogger.LogFlush(fixtureType, roomName, waterUsed, triggerSource, triggeredBy, usageStartTime, endTime);
        }

        Debug.Log($"[Sink] Stopped for {triggeredBy} | Duration: {elapsedGameSeconds:F2} game seconds | Water: {waterUsed}L");

        isRunning = false;
        waitingToStop = false;
        triggeredBy = "";
    }

    public bool IsPlayerInZone()
    {
        return playerInZone;
    }
}