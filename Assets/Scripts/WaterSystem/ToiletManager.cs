using UnityEngine;
using System;
using System.IO;

public class ToiletManager : MonoBehaviour
{
    public string fixtureType = "Toilet";
    public float waterPerUse = 6.0f;
    public string roomName = "Bathroom";
    public float flushDuration = 6f;
    public WaterLogger waterLogger;
    public AudioSource flushSound;

    private bool isFlushing = false;
    private DateTime flushStartTime;
    private string currentTriggerSource;
    private string currentTriggeredBy;

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.F)) && !isFlushing)
        {
            StartFlush("Manual", "Key F");
        }
    }

    public void StartFlush(string TriggerSource, string TriggeredBy)
    {
        if(isFlushing) return;

        isFlushing = true;
        flushStartTime = DateTime.Now;
        currentTriggerSource = TriggerSource;
        currentTriggeredBy = TriggeredBy;

        if (flushSound != null) flushSound.Play();

        Invoke(nameof(EndFlush), flushDuration);
    }

    public void EndFlush()
    {
        DateTime flushEndTime = DateTime.Now;

        if (waterLogger != null)
        {
            waterLogger.LogFlush(fixtureType, roomName, waterPerUse, currentTriggerSource, currentTriggeredBy, flushStartTime, flushEndTime);
        }

        isFlushing = false;
    }

    public void TryFlushFromPlayer(string PlayerName)
    {
        if(!isFlushing)
        {
            StartFlush("Player", PlayerName);
        }
    }
}