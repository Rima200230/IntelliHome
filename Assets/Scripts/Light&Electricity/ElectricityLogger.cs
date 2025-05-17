using UnityEngine;
using System;
using System.IO;

public class ElectricityLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.persistentDataPath, "electricity_log.csv");

        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameStartTime,GameEndTime,FixtureType,RoomName,ConsumedPowerWh,TriggerSource,TriggeredBy\n");
        }

        Debug.Log($"[ElectricityLogger] Log file at: {csvPath}");
    }

    public void LogElectricityUsage(DateTime startTime, DateTime endTime, string fixtureType, string roomName, float consumedPowerKWh, string triggerSource, string triggeredBy)
    {
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss},{endTime:dd.MM.yyyy HH:mm:ss},{fixtureType},{roomName},{consumedPowerKWh},{triggerSource},{triggeredBy}";

        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("Electricity Usage logged: " + entry);
    }
}