using UnityEngine;
using System;

public class HeaterController : MonoBehaviour
{
    public GameObject ledIndicator;
    public Material ledOnMaterial;
    public Material ledOffMaterial;
    public SyntheticWeatherLoader weatherLoader;
    public HeaterLogger logger;

    [Header("Heater Info")]
    public string fixtureType = "PanelHeater";
    public string roomName = "LivingRoom";
    public float heaterPowerWatt = 2000f; // Power in Watts

    [Header("Control Settings")]
    public float temperatureThreshold = 18f;
    public bool autoMode = false;
    public KeyCode manualToggleKey = KeyCode.H;

    // State
    private bool heatingOn = false;
    private DateTime? heatingStartTime = null;
    private string triggerSource = "";
    private string triggeredBy = "";

    void Start()
    {
        UpdateLED();
        if (logger == null) logger = GetComponent<HeaterLogger>();
    }

    void Update()
    {
        // Manual toggle 
        if (!autoMode && Input.GetKeyDown(manualToggleKey))
        {
            ToggleHeating("Manual", "Player");
        }


        // Switch between manual/auto (M key)
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("Heater AutoMode toggled. Now: " + (autoMode ? "ON" : "OFF"));
        }

        // Auto mode: toggle based on temperature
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
            Debug.Log("Heater ON");
        }
        else
        {
            heatingOn = false;
            DateTime heatingEndTime = currentTime;

            // Only log if there is a valid session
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
            Debug.Log("Heater OFF");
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
        if (weatherLoader != null && TimeManager.Instance != null)
        {
            DateTime gameDate = TimeManager.Instance.GetGameTime();
            string dateStr = gameDate.ToString("yyyy-MM-dd");
            var weather = weatherLoader.GetWeatherForDate(dateStr);
            if (weather != null) return weather.tavg;
        }
        return 20f; // fallback if weather data missing
    }
}
