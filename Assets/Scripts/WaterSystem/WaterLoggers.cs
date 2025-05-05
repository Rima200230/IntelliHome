using UnityEngine;
using System;
using System.IO;

public class WaterLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.persistentDataPath, "water_log.csv");

        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "StartTime,EndTime,FixtureType,Room,VolumeUsedL,TriggerSource, TriggeredBy\n");
        }
        Debug.Log($"[WaterLogger] Log file path: {csvPath}");
    }

    public void LogFlush(string fixtureType, string roomName, float waterPerUse, string triggerSource, string triggeredBy, DateTime startTime, DateTime endTime)
    {
        string entry = $"{startTime:yyyy:MM:dd HH:mm:ss},{endTime:yyyy:MM:dd HH:mm:ss},{fixtureType},{roomName},{waterPerUse},{triggerSource},{triggeredBy}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("Flush logged: " + entry);
    }
}