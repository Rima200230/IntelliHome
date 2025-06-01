using UnityEngine;
using System;
using System.IO;

public class WaterLogger : MonoBehaviour
{
    private string csvPath;

    // Called once at the beginning of play mode
    void Start()
    {
        // Define the path where the CSV will be stored
        csvPath = Path.Combine(Application.persistentDataPath, "water_log.csv");

        // Create file and write header if it doesn't already exist
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameStartTime,GameEndTime,FixtureType,Room,VolumeUsedL,TriggerSource, TriggeredBy\n");
        }
        Debug.Log($"[WaterLogger] Log file path: {csvPath}");
    }

    // Logs a single water usage event to the CSV
    public void LogFlush(string fixtureType, string roomName, float waterPerUse, string triggerSource, string triggeredBy, DateTime startTime, DateTime endTime)
    {
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss},{endTime:dd.MM.yyyy HH:mm:ss},{fixtureType},{roomName},{waterPerUse},{triggerSource},{triggeredBy}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("Water Usage logged: " + entry);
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
                Debug.Log("[WaterLogger] CSV log deleted on simulation stop.");
            }
        }
    }
#endif
*/
}