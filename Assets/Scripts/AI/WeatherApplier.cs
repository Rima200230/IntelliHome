using System;
using UnityEngine;

[Serializable]
public class WeatherData
{
    public string date;
    public float tavg;
    public float tmin;
    public float tmax;
    public float tsun;
    public float snow;
}

public class WeatherApplier : MonoBehaviour
{
    public void ApplyWeather(WeatherData weather)
    {
        Debug.Log($" Wetter für {weather.date} wird angewendet:");
        Debug.Log($"  ⮡ Temp: {weather.tavg}°C | Min: {weather.tmin}°C | Max: {weather.tmax}°C");
        Debug.Log($"  ⮡ Sonne: {weather.tsun} h | Schnee: {weather.snow} mm");

        //  Hier kannst du z. B. Materialien ändern, Licht anpassen etc.
        // Beispiel: mehr Schnee = mehr weißes Terrain, weniger Sonne = dunkleres Licht
    }
}