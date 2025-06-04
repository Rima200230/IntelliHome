using UnityEngine;

public class SimulatedWeatherProvider : MonoBehaviour
{
    public float minTemp = 15f;
    public float maxTemp = 30f;
    public float randomTempUpdateInterval = 60f; // seconds
    public float simulatedTemperature = 20f;

    private float lastRandomTempUpdateTime = -999f;

    void Awake()
    {
        // Ensure there's only one instance
        if (_instance == null) _instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        float now = Time.time;
        if (now - lastRandomTempUpdateTime > randomTempUpdateInterval)
        {
            simulatedTemperature = UnityEngine.Random.Range(minTemp, maxTemp);
            lastRandomTempUpdateTime = now;
            Debug.Log($"[SimulatedWeather] New temp: {simulatedTemperature}°C");
        }
    }

    // Singleton pattern for easy access
    private static SimulatedWeatherProvider _instance;
    public static SimulatedWeatherProvider Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<SimulatedWeatherProvider>();
            return _instance;
        }
    }

    public float GetSimulatedTemperature()
    {
        return simulatedTemperature;
    }
}
