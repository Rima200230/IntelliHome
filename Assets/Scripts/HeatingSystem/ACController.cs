using UnityEngine;
using System;

public class ACController : MonoBehaviour
{
    // LED indicator to show AC status visually
    public GameObject ledIndicator;
    public Material ledOnMaterial;
    public Material ledOffMaterial;
    public HVACLogger logger;
    public ElectricityLogger electricityLogger;


    [Header("AC Info")]
    public string fixtureType = "SplitAC";
    public string roomName = "LivingRoom";
    public float acPowerWatt = 1500f;

    [Header("Control Settings")]
    public float acTemperatureThreshold = 25f; // AC ON if temp > threshold
    public bool autoMode = true;
    public KeyCode manualToggleKey = KeyCode.C;

    // Internal state
    private bool acOn = false;
    private DateTime? acStartTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    void Start()
    {
        // Set LED color based on initial state
        UpdateLED();
        if (logger == null) logger = GetComponent<HVACLogger>();
        if (electricityLogger == null) electricityLogger = FindObjectOfType<ElectricityLogger>();
    }

    void Update()
    {
        // Manual control
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleAC("Manual", $"Key {manualToggleKey}");
        }

        // Toggle auto mode with 'M' key
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("AC AutoMode toggled. Now: " + (autoMode ? "ON" : "OFF"));
        }

        // Automatic control based on temperature
        if (autoMode)
        {
            float currentTemp = GetCurrentTemperature();

            // Turn ON if temperature exceeds threshold
            if (currentTemp > acTemperatureThreshold && !acOn)
            {
                ToggleAC("Temperature", "System");
            }
            // Turn OFF if temperature falls below threshold
            else if (currentTemp <= acTemperatureThreshold && acOn)
            {
                ToggleAC("Temperature", "System");
            }
        }
    }

    // Turns the AC ON or OFF
    void ToggleAC(string source, string by)
    {
        float currentTemp = GetCurrentTemperature();
        DateTime currentTime = TimeManager.Instance.GetGameTime();

        if (!acOn)
        {
            // AC turning ON
            acOn = true;
            acStartTime = currentTime;
            triggerSource = source;
            triggeredBy = by;

            Debug.Log($"❄️ AC ON [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        else
        {
            // AC turning OFF
            acOn = false;
            DateTime acEndTime = currentTime;

            if (acStartTime.HasValue)
            {
                // Calculate power consumption
                float hoursOn = (float)(acEndTime - acStartTime.Value).TotalHours;
                float consumedPowerWh = acPowerWatt * hoursOn;

                // Log AC usage (logs only temperature)
                logger?.LogHVACUsage(
                    acStartTime.Value,
                    acEndTime,
                    fixtureType,
                    roomName,
                    consumedPowerWh,
                    triggerSource,
                    triggeredBy,
                    currentTemp  // Only indoor temp — humidity & AQI are optional
                );
                electricityLogger?.LogElectricityUsage(acStartTime.Value, acEndTime, fixtureType, roomName, consumedPowerWh, triggerSource, triggeredBy);

                acStartTime = null;
            }

            Debug.Log($"🛑 AC OFF [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }

        UpdateLED();// Update the LED indicator color
    }

    // Switch LED material based on AC state
    void UpdateLED()
    {
        if (ledIndicator != null)
        {
            var renderer = ledIndicator.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material[] mats = renderer.materials;
                mats[0] = acOn ? ledOnMaterial : ledOffMaterial;
                renderer.materials = mats;
            }
        }
    }

    // Returns current simulated temperature
    float GetCurrentTemperature()
    {
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}