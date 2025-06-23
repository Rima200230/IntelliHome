using UnityEngine;

public class SimulatedWeatherProvider : MonoBehaviour
{
    [Header("Temperature Settings")]
    public float minTemp = 15f;
    public float maxTemp = 30f;
    public float simulatedTemperature = 20f;

    [Header("Humidity Settings")]
    public float minHumidity = 30f;
    public float maxHumidity = 80f;
    public float humidity = 50f;

    [Header("Air Quality Settings (AQI)")]
    public float minAQI = 20f;    // Good air quality
    public float maxAQI = 150f;   // Poor air quality
    public float airQualityIndex = 60f;

    [Header("Update Frequency")]
    public float updateInterval = 60f; // in seconds

    private float lastUpdateTime = -999f;

    // Singleton pattern so other scripts can easily access this instance
    private static SimulatedWeatherProvider _instance;
    public static SimulatedWeatherProvider Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<SimulatedWeatherProvider>();
            return _instance;
        }
    }

    void Awake()
    {
        // Ensure only one instance exists
        if (_instance == null)
            _instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        float now = Time.time;

        // Check if it's time to update the simulated weather
        if (now - lastUpdateTime > updateInterval)
        {
            // Randomly change values within the defined range
            simulatedTemperature = Random.Range(minTemp, maxTemp);
            humidity = Random.Range(minHumidity, maxHumidity);
            airQualityIndex = Random.Range(minAQI, maxAQI);

            lastUpdateTime = now;

            // Output the new values to the console
            Debug.Log($"[SimulatedWeather] Temp: {simulatedTemperature:0.0}°C | " +
                      $"Humidity: {humidity:0.0}% | AQI: {airQualityIndex:0.0}");
        }
    }

    // Accessors for other scripts
    public float GetSimulatedTemperature() => simulatedTemperature;
    public float GetHumidity() => humidity;
    public float GetAirQualityIndex() => airQualityIndex;
}
