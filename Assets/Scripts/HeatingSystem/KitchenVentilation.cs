using UnityEngine;
using System;
using System.Collections;

public class KitchenVentilation : MonoBehaviour
{
    public Renderer coverRenderer;
    public AudioSource fanSound;
    public HVACLogger logger;
    public KitchenEnvironment environment;

    public Color offColor = Color.white;
    public Color onColor = Color.yellow;
    public float glowSpeed = 2f;

    public float humidityThreshold = 60f;
    public float airQualityThreshold = 100f;
    public float ventPowerWatt = 120f;
    public string roomName = "Kitchen";

    private bool fanOn = false;
    private DateTime? startTime = null;

    void Update()
    {
        if (environment == null) return;

        bool needsFan = environment.humidity > humidityThreshold || environment.airQualityIndex > airQualityThreshold;

        if (needsFan && !fanOn)
        {
            ToggleFan(true);
        }
        else if (!needsFan && fanOn)
        {
            ToggleFan(false);
        }

        AnimateEmission();
    }

    void ToggleFan(bool on)
    {
        fanOn = on;

        if (on)
        {
            startTime = TimeManager.Instance.GetGameTime();
            if (fanSound != null) fanSound.Play();
            Debug.Log("🌀 Kitchen Ventilation ON");
        }
        else
        {
            if (fanSound != null) fanSound.Stop();

            DateTime now = TimeManager.Instance.GetGameTime();

            if (startTime.HasValue)
            {
                float durationHours = (float)(now - startTime.Value).TotalHours;
                float usedPower = ventPowerWatt * durationHours;

                logger?.LogHVACUsage(
                    startTime.Value, now,
                    "KitchenVent", roomName,
                    usedPower, "Auto", "HumidityOrAQI",
                    environment.humidity, environment.humidity, environment.airQualityIndex
                );
            }

            Debug.Log("🛑 Kitchen Ventilation OFF");
        }
    }

    void AnimateEmission()
    {
        if (coverRenderer == null) return;

        float intensity = fanOn ? (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f : 0f;
        Color glow = Color.Lerp(offColor, onColor, intensity) * (fanOn ? 2f : 0f);
        coverRenderer.material.SetColor("_EmissionColor", glow);
    }
}
