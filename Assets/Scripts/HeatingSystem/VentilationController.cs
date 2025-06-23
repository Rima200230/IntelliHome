using UnityEngine;
using System;

public class VentilationController : MonoBehaviour
{
    [Header("Visuals & Sound")]
    public Renderer coverRenderer;               
    public Color baseColor = Color.white;        
    public Color activeGlowColor = Color.cyan;   
    public float glowSpeed = 2f;
    public AudioSource ventilationSound;         

    [Header("Control Settings")]
    public float tempDeltaThreshold = 2f;
    public float humidityThreshold = 60f;
    public float airQualityThreshold = 100f;
    public bool autoMode = true;
    public KeyCode manualToggleKey = KeyCode.V;

    [Header("Ventilation State")]
    public float ventPowerWatt = 100f;
    public string fixtureType = "VentilationPanel";
    public string roomName = "LivingRoom";
    public HVACLogger logger;

    // Internal state tracking
    private bool ventilationOn = false;
    private DateTime? startTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    void Start()
    {
        // Ensure logger is assigned
        if (logger == null) logger = GetComponent<HVACLogger>();
        UpdateEmission(0f); // Start without glow
    }

    void Update()
    {
        HandleManualToggle();
        HandleAutoMode();
        AnimateGlow();
    }

    void HandleManualToggle()
    {
        // Toggle ventilation manually using the assigned key
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleVentilation("Manual", $"Key {manualToggleKey}");
        }

        // Toggle between Auto and Manual mode using key M
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("Ventilation AutoMode: " + (autoMode ? "ON" : "OFF"));
        }
    }

    void HandleAutoMode()
    {
        if (!autoMode) return;

        float indoorTemp = GetIndoorTemperature();
        float outdoorTemp = SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
        float humidity = SimulatedWeatherProvider.Instance.humidity;
        float aqi = SimulatedWeatherProvider.Instance.airQualityIndex;

        // Check if any of the conditions require ventilation
        bool needsVentilation =
            (indoorTemp > outdoorTemp + tempDeltaThreshold) ||
            (humidity > humidityThreshold) ||
            (aqi > airQualityThreshold);

        // Only toggle if state needs to change
        if (needsVentilation != ventilationOn)
        {
            ToggleVentilation("Auto", "Environmental");
        }

        // Log warning if AQI is bad
        if (aqi > airQualityThreshold)
        {
            Debug.LogWarning($"⚠️ Poor air quality in {roomName}! AQI: {aqi:0.0}");
        }
    }

    void ToggleVentilation(string source, string by)
    {
        DateTime now = TimeManager.Instance.GetGameTime();

        if (!ventilationOn)
        {
            // Turn ON
            ventilationOn = true;
            startTime = now;
            triggerSource = source;
            triggeredBy = by;

            if (ventilationSound != null)
            {
                ventilationSound.loop = true;
                if (!ventilationSound.isPlaying)
                    ventilationSound.Play();
            }

            // Log ventilation start info
            float indoorTemp = GetIndoorTemperature();
            float humidity = SimulatedWeatherProvider.Instance.humidity;
            float aqi = SimulatedWeatherProvider.Instance.airQualityIndex;

            Debug.Log(
                $"🌀 Ventilation ON [{roomName}]\n" +
                $"→ Trigger: {source} | Cause: {by}\n" +
                $"→ Indoor Temp: {indoorTemp:0.0}°C | Humidity: {humidity:0.0}% | AQI: {aqi:0.0}\n" +
                $"→ Estimated Power Usage: 0.00 Wh (starting)"
            );
        }
        else
        {
            // Turn OFF
            ventilationOn = false;

            if (ventilationSound != null && ventilationSound.isPlaying)
            {
                ventilationSound.Stop();
            }

            // Log usage time and energy
            if (startTime.HasValue)
            {
                TimeSpan duration = now - startTime.Value;
                float hoursOn = (float)duration.TotalHours;
                float energyUsed = ventPowerWatt * hoursOn;

                float indoorTemp = GetIndoorTemperature();
                float humidity = SimulatedWeatherProvider.Instance.humidity;
                float aqi = SimulatedWeatherProvider.Instance.airQualityIndex;

                logger?.LogHVACUsage(
                    startTime.Value,
                    now,
                    fixtureType,
                    roomName,
                    energyUsed,
                    triggerSource,
                    triggeredBy,
                    indoorTemp,
                    humidity,
                    aqi
                );

                Debug.Log(
                    $"🛑 Ventilation OFF [{roomName}]\n" +
                    $"→ Ran for: {duration.Minutes}m {duration.Seconds}s | Energy Used: {energyUsed:0.00} Wh\n" +
                    $"→ Triggered by: {triggerSource} | {triggeredBy}"
                );

                startTime = null;
            }
            else
            {
                Debug.Log($"🛑 Ventilation OFF [{roomName}]");
            }
        }
    }


    void AnimateGlow()
    {
        if (coverRenderer == null) return;

        float glowStrength = ventilationOn
            ? (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f
            : 0f;

        UpdateEmission(glowStrength);
    }

    void UpdateEmission(float strength)
    {
        // Lerp between off and active color based on strength and apply it
        Color emissionColor = Color.Lerp(baseColor, activeGlowColor, strength) * (strength > 0 ? 2f : 0f);
        coverRenderer.material.SetColor("_EmissionColor", emissionColor);
    }

    float GetIndoorTemperature()
    {
        // Read indoor temp from SimulatedWeatherProvider
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}