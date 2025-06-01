using UnityEngine;
using System;
using System.IO;

public class ElectricityLogger : MonoBehaviour
{
    private string csvPath;

    // Called once at the beginning of play mode
    void Start()
    {
        // Define the path where the CSV will be stored
        csvPath = Path.Combine(Application.persistentDataPath, "electricity_log.csv");

        // Create file and write header if it doesn't already exist
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameStartTime,GameEndTime,FixtureType,RoomName,ConsumedPowerWh,TriggerSource,TriggeredBy\n");
        }

        Debug.Log($"[ElectricityLogger] Log file at: {csvPath}");
    }

    // Logs a single electricity usage event to the CSV
    public void LogElectricityUsage(DateTime startTime, DateTime endTime, string fixtureType, string roomName, float consumedPowerKWh, string triggerSource, string triggeredBy)
    {
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss},{endTime:dd.MM.yyyy HH:mm:ss},{fixtureType},{roomName},{consumedPowerKWh},{triggerSource},{triggeredBy}";
        File.AppendAllText(csvPath, entry + "\n"); // Append the log entry to the file
        Debug.Log("Electricity Usage logged: " + entry);
    }

/*
#if UNITY_EDITOR
    // This method is called when exiting play mode in the editor
    void OnApplicationQuit()
    {
        // Only delete log file when exiting play mode, not on a real build quit
        if (Application.isEditor && !Application.isPlaying)
        {
            if (File.Exists(csvPath))
            {
                File.Delete(csvPath);
                Debug.Log("[ElectricityLogger] CSV log deleted on simulation stop.");
            }
        }
    }
#endif
*/
}