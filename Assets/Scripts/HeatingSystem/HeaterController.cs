using UnityEngine;
using System;

public class HeaterController : MonoBehaviour
{
    // Visual LED indicators
    public GameObject ledIndicator;
    public Material ledOnMaterial;
    public Material ledOffMaterial;
    public HVACLogger logger;
    public ElectricityLogger electricityLogger;

    [Header("Heater Info")]
    public string fixtureType = "PanelHeater";
    public string roomName = "LivingRoom";
    public float heaterPowerWatt = 2000f;

    [Header("Control Settings")]
    public float temperatureThreshold = 18f; // Heater ON if temp < threshold
    public bool autoMode = true;
    public KeyCode manualToggleKey = KeyCode.H;

    // Internal state tracking
    private bool heatingOn = false;
    private DateTime? heatingStartTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    void Start()
    {
        UpdateLED();
        if (logger == null) logger = GetComponent<HVACLogger>();
        if (electricityLogger == null) electricityLogger = FindObjectOfType<ElectricityLogger>();
    }

    void Update()
    {
        // Manual toggle
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleHeating("Manual", $"Key {manualToggleKey}");
        }

        // Toggle auto mode 
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("Heater AutoMode toggled. Now: " + (autoMode ? "ON" : "OFF"));
        }

        // Automatic temperature control
        if (autoMode)
        {
            float currentTemp = GetCurrentTemperature();

            // Turn heater ON if temp is too low
            if (currentTemp < temperatureThreshold && !heatingOn)
            {
                ToggleHeating("Temperature", "System");
            }
            // Turn heater OFF if temp is now high enough
            else if (currentTemp >= temperatureThreshold && heatingOn)
            {
                ToggleHeating("Temperature", "System");
            }
        }
    }

    // Turns the heater ON or OFF
    void ToggleHeating(string source, string by)
    {
        float currentTemp = GetCurrentTemperature();
        DateTime currentTime = TimeManager.Instance.GetGameTime();

        if (!heatingOn)
        {
            // Heater turns ON
            heatingOn = true;
            heatingStartTime = currentTime;
            triggerSource = source;
            triggeredBy = by;

            Debug.Log($"🔥 Heater ON [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        else
        {
            // Heater turns OFF
            heatingOn = false;
            DateTime heatingEndTime = currentTime;

            if (heatingStartTime.HasValue)
            {
                // Calculate power consumption and log usage
                float hoursOn = (float)(heatingEndTime - heatingStartTime.Value).TotalHours;
                float consumedPowerWh = heaterPowerWatt * hoursOn;

                logger?.LogHVACUsage(
                    heatingStartTime.Value,
                    heatingEndTime,
                    fixtureType,
                    roomName,
                    consumedPowerWh,
                    triggerSource,
                    triggeredBy,
                    currentTemp // temperature only
                );

                electricityLogger?.LogElectricityUsage(heatingStartTime.Value, heatingEndTime, fixtureType, roomName, consumedPowerWh, triggerSource, triggeredBy);

                heatingStartTime = null;
            }

            Debug.Log($"🛑 Heater OFF [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        // Change LED color
        UpdateLED();
    }

    // Changes the LED material based on whether heater is ON or OFF
    void UpdateLED()
    {
        if (ledIndicator != null)
        {
            var renderer = ledIndicator.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material[] mats = renderer.materials;
                mats[0] = heatingOn ? ledOnMaterial : ledOffMaterial;
                renderer.materials = mats;
            }
        }
    }

    // Gets the current temperature from the weather simulation system
    float GetCurrentTemperature()
    {
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}