using UnityEngine;
using System;
using System.Collections;

public class ToiletVentilation : MonoBehaviour
{
    // Visual and sound components
    public Renderer coverRenderer;
    public AudioSource fanSound;
    public HVACLogger logger;

    // Glow settings
    public Color offColor = Color.white;
    public Color onColor = Color.cyan;
    public float glowSpeed = 2f;

    // Power usage
    public float ventPowerWatt = 100f;
    public string roomName = "Toilet";

    [Header("Fan Auto-Off Settings")]
    [Tooltip("In-game seconds the fan stays on after last person exits")]
    public float fanOffDelaySeconds = 300f; // 5 in-game minutes

    // Internal tracking
    private bool fanOn = false;
    private DateTime? startTime = null;
    private Coroutine fanOffCoroutine = null;
    private int occupants = 0;

    void Update()
    {
        AnimateEmission();
    }

    public void OnPlayerEnter()
    {
        occupants++;

        if (occupants == 1)
        {
            // Cancel any shutdown countdown
            if (fanOffCoroutine != null)
            {
                StopCoroutine(fanOffCoroutine);
                fanOffCoroutine = null;
            }

            TurnOnFan("First Entry");
        }
    }

    public void OnPlayerExit()
    {
        occupants = Mathf.Max(occupants - 1, 0);

        if (occupants == 0 && fanOffCoroutine == null)
        {
            fanOffCoroutine = StartCoroutine(DelayedFanOff());
        }
    }

    IEnumerator DelayedFanOff()
    {
        DateTime delayEndTime = TimeManager.Instance.GetGameTime().AddSeconds(fanOffDelaySeconds);

        while (TimeManager.Instance.GetGameTime() < delayEndTime)
        {
            if (occupants > 0)
            {
                fanOffCoroutine = null;
                yield break; // Someone re-entered
            }
            yield return null;
        }

        TurnOffFan("Auto Timeout");
        fanOffCoroutine = null;
    }

    void TurnOnFan(string trigger)
    {
        if (fanOn) return;

        fanOn = true;
        startTime = TimeManager.Instance.GetGameTime();

        if (fanSound != null && !fanSound.isPlaying)
            fanSound.Play();

        Debug.Log($"🌀 Toilet Fan ON | Triggered by: {trigger}");
    }

    void TurnOffFan(string trigger)
    {
        if (!fanOn) return;

        if (fanSound != null && fanSound.isPlaying)
            fanSound.Stop();

        DateTime now = TimeManager.Instance.GetGameTime();

        if (startTime.HasValue)
        {
            float durationHours = (float)(now - startTime.Value).TotalHours;
            float usedPower = ventPowerWatt * durationHours;

            logger?.LogHVACUsage(
                startTime.Value, now,
                "VentilationPanel", roomName,
                usedPower, trigger, "Auto", 0f, 0f, 0f
            );
        }

        startTime = null;
        fanOn = false;
        Debug.Log("🛑 Toilet Fan OFF");
    }

    void AnimateEmission()
    {
        if (coverRenderer == null || !fanOn) return;

        float intensity = (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f;
        Color glow = Color.Lerp(offColor, onColor, intensity) * 2f;
        coverRenderer.material.SetColor("_EmissionColor", glow);
    }

    // ✅ ADD THIS METHOD — lets DeviceManager ask: "Is the fan running?"
    public bool IsRunning()
    {
        return fanOn;
    }
}
