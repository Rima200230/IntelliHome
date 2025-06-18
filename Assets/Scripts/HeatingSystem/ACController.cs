using UnityEngine;
using System;

public class ACController : MonoBehaviour
{
    public GameObject ledIndicator;
    public Material ledOnMaterial;
    public Material ledOffMaterial;
    public HVACLogger logger;

    [Header("AC Info")]
    public string fixtureType = "SplitAC";
    public string roomName = "LivingRoom";
    public float acPowerWatt = 1500f;

    [Header("Control Settings")]
    public float acTemperatureThreshold = 25f; // AC ON if temp > threshold
    public bool autoMode = true;
    public KeyCode manualToggleKey = KeyCode.C;

    // State
    private bool acOn = false;
    private DateTime? acStartTime = null;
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
            ToggleAC("Manual", $"Key {manualToggleKey}");
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("AC AutoMode toggled. Now: " + (autoMode ? "ON" : "OFF"));
        }

        if (autoMode)
        {
            float currentTemp = GetCurrentTemperature();
            if (currentTemp > acTemperatureThreshold && !acOn)
            {
                ToggleAC("Auto", "Temperature");
            }
            else if (currentTemp <= acTemperatureThreshold && acOn)
            {
                ToggleAC("Auto", "Temperature");
            }
        }
    }

    void ToggleAC(string source, string by)
    {
        float currentTemp = GetCurrentTemperature();
        DateTime currentTime = TimeManager.Instance.GetGameTime();

        if (!acOn)
        {
            acOn = true;
            acStartTime = currentTime;
            triggerSource = source;
            triggeredBy = by;

            Debug.Log($"❄️ AC ON [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
        }
        else
        {
            acOn = false;
            DateTime acEndTime = currentTime;

            if (acStartTime.HasValue)
            {
                float hoursOn = (float)(acEndTime - acStartTime.Value).TotalHours;
                float consumedPowerWh = acPowerWatt * hoursOn;

                // ✅ Updated logging method with only indoorTemp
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

                acStartTime = null;
            }

            Debug.Log($"🛑 AC OFF [{roomName}] | Temp: {currentTemp:0.0}°C | Source: {source}");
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
                mats[0] = acOn ? ledOnMaterial : ledOffMaterial;
                renderer.materials = mats;
            }
        }
    }

    float GetCurrentTemperature()
    {
        return SimulatedWeatherProvider.Instance.GetSimulatedTemperature();
    }
}
