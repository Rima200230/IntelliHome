using System;
using System.IO;
using UnityEngine;

public class SleepLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.dataPath, "sleep_log.csv");

        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "Player,Start,End,Duration,Location\n");
        }

        Debug.Log($"[SleepLogger] Log file at: {csvPath}");
    }

    public void LogSleep(string playerName, DateTime start, DateTime end, float duration, string location)
    {
        string entry = $"{playerName},{start:dd.MM.yyyy HH:mm:ss},{end:dd.MM.yyyy HH:mm:ss},{duration:F2}h,{location}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log("Sleep logged: " + entry);
    }
}