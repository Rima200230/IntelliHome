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
    public ElectricityLogger electricityLogger; // ✅ Added

    // Internal state tracking
    private bool ventilationOn = false;
    private DateTime? startTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    // AQI warning state
    private bool aqiWasBad = false;
    private DateTime lastAQICheckTime = DateTime.MinValue;
    public float aqiRecheckCooldownHours = 5f; // ~2 real mins if 10 min = 1 day

    void Start()
    {
        if (logger == null) logger = GetComponent<HVACLogger>();
        if (electricityLogger == null) electricityLogger = FindObjectOfType<ElectricityLogger>(); // Optional auto-assign
        UpdateEmission(0f);
    }

    void Update()
    {
        HandleManualToggle();
        HandleAutoMode();
        AnimateGlow();
    }

    void HandleManualToggle()
    {
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleVentilation("Manual", $"Key {manualToggleKey}");
        }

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

        bool needsVentilation =
            (indoorTemp > outdoorTemp + tempDeltaThreshold) ||
            (humidity > humidityThreshold) ||
            (aqi > airQualityThreshold);

        if (needsVentilation != ventilationOn)
        {
            ToggleVentilation("Environmental", "System");
        }

        DateTime now = TimeManager.Instance.GetGameTime();

        if (aqi > airQualityThreshold)
        {
            TimeSpan sinceLast = now - lastAQICheckTime;

            if (!aqiWasBad)
            {
                Debug.LogWarning($"⚠️ Poor air quality in {roomName}! AQI: {aqi:0.0}");
                lastAQICheckTime = now;
                aqiWasBad = true;
            }
            else if (sinceLast.TotalHours >= aqiRecheckCooldownHours)
            {
                Debug.LogWarning($"⚠️ Continued poor air quality in {roomName}! AQI: {aqi:0.0}");
                lastAQICheckTime = now;
            }
        }
        else
        {
            aqiWasBad = false;
        }
    }

    void ToggleVentilation(string source, string by)
    {
        DateTime now = TimeManager.Instance.GetGameTime();

        if (!ventilationOn)
        {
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
            ventilationOn = false;

            if (ventilationSound != null && ventilationSound.isPlaying)
            {
                ventilationSound.Stop();
            }

            if (startTime.HasValue)
            {
                TimeSpan duration = now - startTime.Value;
                float hoursOn = (float)duration.TotalHours;
                float energyUsed = ventPowerWatt * hoursOn;

                float indoorTemp = GetIndoorTemperature();
                float humidity = SimulatedWeatherProvider.Instance.humidity;
                float aqi = SimulatedWeatherProvider.Instance.airQualityIndex;

                // Log to HVACLogger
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

                // ✅ Log to ElectricityLogger
                electricityLogger?.LogElectricityUsage(
                    startTime.Value,
                    now,
                    fixtureType,
                    roomName,
                    energyUsed,
                    triggerSource,
                    triggeredBy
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
        Color emissionColor = Color.Lerp(baseColor, activeGlowColor, strength) * (strength > 0 ? 2f : 0f);
        coverRenderer.material.SetColor("_EmissionColor", emissionColor);
    }

    float GetIndoorTemperature()
    {
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}