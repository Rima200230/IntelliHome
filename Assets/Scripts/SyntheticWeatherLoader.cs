using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;


public class SyntheticWeatherLoader : MonoBehaviour
{
    public string fileName = "synthetic_weather_2025_04.json";  // Standard-Dateiname
    public List<WeatherData> weatherData = new List<WeatherData>();


    void Start()
    {
          LoadWeatherData(fileName);

    // Beispielanwendung: Wendet Wetter vom 27. April 2025 an
    var applier = GetComponent<WeatherApplier>();
    var weather = GetWeatherForDate("2025-04-27");
    if (weather != null && applier != null)
    {
        applier.ApplyWeather(weather);
    }
    }

    void LoadWeatherData(string filename)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "WeatherData", filename);

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            weatherData = new List<WeatherData>(JsonHelper.FromJson<WeatherData>(json));
        }
        else
        {
            Debug.LogError(" Datei nicht gefunden: " + filePath);
        }
    }
    public WeatherData GetWeatherForDate(string targetDate)

   {
    foreach (var day in weatherData)
    {
        if (day.date == targetDate)
        {
            return day;
        }
    }
    Debug.LogWarning("Kein Wetter gefunden für: " + targetDate);
    return null;
    }
}
