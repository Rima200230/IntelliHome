using System;
using System.IO;
using UnityEngine;

public class SleepLogger : MonoBehaviour
{
    private string csvPath;

    // Called once at the beginning of play mode
    void Start()
    {
        // Define the path where the CSV will be stored
        csvPath = Path.Combine(Application.persistentDataPath, "sleep_log.csv");

        // Create file and write header if it doesn't already exist
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "Player,Start,End,Duration,Location\n");
        }

        Debug.Log($"[SleepLogger] Log file at: {csvPath}");
    }

    // Logs a sleep event to the CSV
    public void LogSleep(string playerName, DateTime start, DateTime end, int duration, string location)
    {
        string entry = $"{playerName},{start:dd.MM.yyyy HH:mm:ss},{end:dd.MM.yyyy HH:mm:ss},{duration}h,{location}";
        File.AppendAllText(csvPath, entry + "\n"); // Append the log entry to the file
        Debug.Log("Sleep logged: " + entry);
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
                Debug.Log("[SleepLogger] CSV log deleted on simulation stop.");
            }
        }
    }
#endif
*/
}