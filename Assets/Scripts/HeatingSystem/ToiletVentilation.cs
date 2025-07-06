using UnityEngine;
using System;
using System.Collections;

public class ToiletVentilation : MonoBehaviour
{
    public Renderer coverRenderer;
    public AudioSource fanSound;
    public HVACLogger logger;
    public ElectricityLogger electricityLogger; // ✅ NEW

    public Color offColor = Color.white;
    public Color onColor = Color.cyan;
    public float glowSpeed = 2f;

    public float ventPowerWatt = 100f;
    public string roomName = "Toilet";

    [Header("Fan Auto-Off Settings")]
    public float fanOffDelaySeconds = 300f;

    private bool fanOn = false;
    private DateTime? startTime = null;
    private Coroutine fanOffCoroutine = null;
    private int occupants = 0;

    void Update() => AnimateEmission();

    public void OnPlayerEnter()
    {
        occupants++;
        if (occupants == 1 && fanOffCoroutine != null)
        {
            StopCoroutine(fanOffCoroutine);
            fanOffCoroutine = null;
        }
        TurnOnFan("First Entry");
    }

    public void OnPlayerExit()
    {
        occupants = Mathf.Max(occupants - 1, 0);
        if (occupants == 0 && fanOffCoroutine == null)
            fanOffCoroutine = StartCoroutine(DelayedFanOff());
    }

    IEnumerator DelayedFanOff()
    {
        DateTime delayEnd = TimeManager.Instance.GetGameTime().AddSeconds(fanOffDelaySeconds);
        while (TimeManager.Instance.GetGameTime() < delayEnd)
        {
            if (occupants > 0)
            {
                fanOffCoroutine = null;
                yield break;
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
        if (fanSound != null && !fanSound.isPlaying) fanSound.Play();
        Debug.Log($"🌀 Toilet Fan ON | Triggered by: {trigger}");
    }

    void TurnOffFan(string trigger)
    {
        if (!fanOn) return;
        if (fanSound != null && fanSound.isPlaying) fanSound.Stop();
        DateTime now = TimeManager.Instance.GetGameTime();
        if (startTime.HasValue)
        {
            float hours = (float)(now - startTime.Value).TotalHours;
            float power = ventPowerWatt * hours;

            logger?.LogHVACUsage(startTime.Value, now, "VentilationPanel", roomName, power, "Player", trigger, 0f, 0f, 0f);
            electricityLogger?.LogElectricityUsage(startTime.Value, now, "VentilationPanel", roomName, power, trigger, "Auto"); // ✅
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

    public bool IsRunning() => fanOn;
}