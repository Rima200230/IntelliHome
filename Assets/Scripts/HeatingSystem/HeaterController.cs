using UnityEngine;
using System;

public class HeaterController : MonoBehaviour
{
    public GameObject ledIndicator;
    public Material ledOnMaterial;
    public Material ledOffMaterial;
    public HVACLogger logger;

    [Header("Heater Info")]
    public string fixtureType = "PanelHeater";
    public string roomName = "LivingRoom";
    public float heaterPowerWatt = 2000f;

    [Header("Control Settings")]
    public float temperatureThreshold = 18f; // Heater ON if temp < threshold
    public bool autoMode = true;
    public KeyCode manualToggleKey = KeyCode.H;

    // State
    private bool heatingOn = false;
    private DateTime? heatingStartTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    void Start()
    {
        UpdateLED();
        if (logger == null) logger = GetComponent<HVACLogger>();
    }

    void Update()
    {
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleHeating("Manual", $"Key {manualToggleKey}");
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("Heater AutoMode toggled. Now: " + (autoMode ? "ON" : "OFF"));
        }

        if (autoMode)
        {
            float currentTemp = GetCurrentTemperature();
            if (currentTemp < temperatureThreshold && !heatingOn)
            {
                ToggleHeating("Auto", "Temperature");
            }
            else if (currentTemp >= temperatureThreshold && heatingOn)
            {
                ToggleHeating("Auto", "Temperature");
            }
        }
    }

    void ToggleHeating(string source, string by)
    {
        float currentTemp = GetCurrentTemperature();
        DateTime currentTime = TimeManager.Instance.GetGameTime();

        if (!heatingOn)
        {
            heatingOn = true;
            heatingStartTime = currentTime;
            triggerSource = source;
            triggeredBy = by;
            Debug.Log($"Heater ON [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        else
        {
            heatingOn = false;
            DateTime heatingEndTime = currentTime;

            if (heatingStartTime.HasValue)
            {
                float hoursOn = (float)(heatingEndTime - heatingStartTime.Value).TotalHours;
                float consumedPowerWh = heaterPowerWatt * hoursOn;

                if (logger != null)
                {
                    logger.LogHeatingUsage(
                        heatingStartTime.Value,
                        heatingEndTime,
                        fixtureType,
                        roomName,
                        consumedPowerWh,
                        triggerSource,
                        triggeredBy
                    );
                }
                heatingStartTime = null;
            }
            Debug.Log($"Heater OFF [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        UpdateLED();
    }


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

    float GetCurrentTemperature()
    {
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}
