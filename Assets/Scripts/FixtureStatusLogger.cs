using UnityEngine;
using System;
using System.IO;

public class FixtureStatusLogger : MonoBehaviour
{
    private string csvPath;

    // Called once at the beginning of play mode
    void Start()
    { 
        // Define the path where the CSV will be stored
        csvPath = Path.Combine(Application.persistentDataPath, "fixture_status_log.csv");

        // Create file and write header if it doesn't already exist
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameTime,FixtureType,Room,Status\n");
        }
        Debug.Log($"[FixtureStatusLogger] Log file path: {csvPath}");
    }

    // Logs a fixture status(ON/OFF) to the CSV
    public void LogStatus(string fixtureType, string roomName, string status, DateTime gameTime)
    {
        string entry = $"{gameTime:dd.MM.yyyy HH:mm:ss},{fixtureType},{roomName},{status}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("[FixtureStatusLogger] logged: " + entry);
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
                Debug.Log("[FixtureStatusLogger] CSV log deleted on simulation stop.");
            }
        }
    }
#endif
*/
}