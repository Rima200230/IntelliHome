using UnityEngine;
using System;
using System.IO;

public class HeaterLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.persistentDataPath, "heater_log.csv");
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameStartTime,GameEndTime,FixtureType,RoomName,ConsumedPowerWh,TriggerSource,TriggeredBy\n");
        }
        Debug.Log($"[HeaterLogger] Log file at: {csvPath}");
    }

    public void LogHeatingUsage(DateTime startTime, DateTime endTime, string fixtureType, string roomName, float consumedPowerWh, string triggerSource, string triggeredBy)
    {
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss},{endTime:dd.MM.yyyy HH:mm:ss},{fixtureType},{roomName},{consumedPowerWh},{triggerSource},{triggeredBy}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("Heater Usage logged: " + entry);
    }
}
