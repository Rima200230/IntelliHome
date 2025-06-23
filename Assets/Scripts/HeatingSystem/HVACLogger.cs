using UnityEngine;
using System;
using System.IO;

public class HVACLogger : MonoBehaviour
{
    // File path for the CSV log file
    private string csvPath;

    void Start()
    {
        // Set the path to save the HVAC log file
        csvPath = Path.Combine(Application.persistentDataPath, "HVAC_log.csv");

        // If the file doesn't exist, create it and write the header line
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath,
                "GameStartTime,GameEndTime,FixtureType,RoomName,ConsumedPowerWh,TriggerSource,TriggeredBy,IndoorTemp,Humidity,AQI\n");
        }

        // Print the file path in the console for reference
        Debug.Log($"[HVACLogger] Log file at: {csvPath}");
    }

    // Method to log HVAC usage data to the CSV file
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

        // Create a single line of CSV-formatted text
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss}," +
                       $"{endTime:dd.MM.yyyy HH:mm:ss}," +
                       $"{fixtureType},{roomName},{consumedPowerWh}," +
                       $"{triggerSource},{triggeredBy}," +
                       $"{tempStr},{humidityStr},{aqiStr}";

        // Append the line to the log file
        File.AppendAllText(csvPath, entry + "\n");

        // Output log to the Unity Console
        Debug.Log("HVAC Usage logged: " + entry);
    }
}
