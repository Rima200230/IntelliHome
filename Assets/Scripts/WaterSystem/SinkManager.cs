using UnityEngine;
using System;

public class SinkManager : MonoBehaviour
{
    public string fixtureType = "Sink_left";
    public float waterPerSecond = 1.5f;
    public string roomName = "Bathroom";
    public string triggerSource = "Player";

    public AudioSource runningWaterSound;
    public ParticleSystem waterParticles;
    public WaterLogger waterLogger;

    private bool isRunning = false;
    private bool waitingToStop = false;
    private float timer = 0f;
    private float minDuration = 3f;

    private DateTime usageStartTime;
    private string triggeredBy = "";
    private bool playerInZone = false;

    void Update()
    {
        if (isRunning)
        {
            timer += Time.deltaTime;

            if (waitingToStop && timer >= minDuration)
            {
                StopSink();
            }
        }
    }

    public void StartSink(string playerName)
    {
        if (isRunning || waitingToStop) return;

        isRunning = true;
        playerInZone = true;
        triggeredBy = playerName;
        usageStartTime = DateTime.Now;
        timer = 0f;

        if (runningWaterSound != null) runningWaterSound.Play();
        if (waterParticles != null) waterParticles.Play();

        Debug.Log($"[Sink] Started by {triggeredBy}");
    }

    public void OnPlayerExit()
    {
        playerInZone = false;

        if (isRunning && timer >= minDuration)
        {
            StopSink();
        }
        else if (isRunning)
        {
            waitingToStop = true;
        }
    }

    private void StopSink()
    {
        if (!isRunning) return;

        DateTime endTime = DateTime.Now;

        if (runningWaterSound != null) runningWaterSound.Stop();
        if (waterParticles != null) waterParticles.Stop();

        float waterUsed = Mathf.Round(timer * waterPerSecond * 10f) / 10f;

        if (waterLogger != null)
        {
            waterLogger.LogFlush(fixtureType, roomName, waterUsed, triggerSource, triggeredBy, usageStartTime, endTime);
        }

        Debug.Log($"[Sink] Stopped for {triggeredBy} | Duration: {timer:F2}s | Water: {waterUsed}L");

        isRunning = false;
        waitingToStop = false;
        timer = 0f;
        triggeredBy = "";
    }
}