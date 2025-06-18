using UnityEngine;
using System;
using System.IO;

public class WashingMachineResourceLogger : MonoBehaviour
{
    private string csvPath;

    // Called once at the beginning of play mode
    void Start()
    {
        // Define the path where the CSV will be stored
        csvPath = Path.Combine(Application.persistentDataPath, "washing_machine_resource_log.csv");

        // Create file and write header if it doesn't already exist
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "Time,Mode,UsedPowder(g),UsedSoftener(ml),PowderLeft(g),SoftenerLeft(ml)\n");
        }
        Debug.Log($"[WashingMachineResourceLogger] Log path: {csvPath}");
    }

    // Logs washine machine usage and resources used/left
    public void LogResources(string mode, float usedPowder, float usedSoftener, float powderLeft, float softenerLeft, DateTime time)
    {
        string line = $"{time:dd.MM.yyyy HH:mm:ss},{mode},{usedPowder},{usedSoftener},{powderLeft},{softenerLeft}";
        File.AppendAllText(csvPath, line + "\n");
        Debug.Log("[WashingMachineResourceLogger] " + line);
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
                    Debug.Log("[WashingMachineResourceLogger] CSV log deleted on simulation stop.");
                }
            }
        }
    #endif
    */
}