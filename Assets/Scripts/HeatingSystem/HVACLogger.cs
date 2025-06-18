using UnityEngine;
using System;
using System.IO;

public class HVACLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.persistentDataPath, "HVAC_log.csv");

        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath,
                "GameStartTime,GameEndTime,FixtureType,RoomName,ConsumedPowerWh,TriggerSource,TriggeredBy,IndoorTemp,Humidity,AQI\n");
        }

        Debug.Log($"[HVACLogger] Log file at: {csvPath}");
    }

    public void LogHVACUsage(
        DateTime startTime,
        DateTime endTime,
        string fixtureType,
        string roomName,
        float consumedPowerWh,
        string triggerSource,
        string triggeredBy,
        float? indoorTemp = null,
        float? humidity = null,
        float? airQualityIndex = null)
    {
        // Format optional values
        string tempStr = indoorTemp.HasValue ? $"{indoorTemp:0.0}" : "N/A";
        string humidityStr = humidity.HasValue ? $"{humidity:0.0}" : "N/A";
        string aqiStr = airQualityIndex.HasValue ? $"{airQualityIndex:0.0}" : "N/A";

        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss}," +
                       $"{endTime:dd.MM.yyyy HH:mm:ss}," +
                       $"{fixtureType},{roomName},{consumedPowerWh}," +
                       $"{triggerSource},{triggeredBy}," +
                       $"{tempStr},{humidityStr},{aqiStr}";

        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("HVAC Usage logged: " + entry);
    }
}
