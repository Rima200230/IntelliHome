using UnityEngine;
using System;
using System.IO;

public class CoffeeLogger : MonoBehaviour
{
    private string csvPath;

    void Start()
    {
        csvPath = Path.Combine(Application.persistentDataPath, "coffee_log.csv");

        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "GameStartTime,GameEndTime,User,Room,CoffeeType,WaterUsedL,MilkUsedL,ElectricityUsedWh,Result, RemainingWaterL, RemainingMilkL, RemainingCoffeeBeans\n");
        }

        Debug.Log($"[CoffeeLogger] Log file path: {csvPath}");
    }

    public void LogCoffeeUse(string user, string room, string coffeeType, float waterUsed, float milkUsed, float electricityUsed, DateTime startTime, DateTime endTime, float RemainingWaterL, float RemainingMilkL, float RemainingCoffeeBeans)
    {
        string entry = $"{startTime:dd.MM.yyyy HH:mm:ss},{endTime:dd.MM.yyyy HH:mm:ss},{user},{room},{coffeeType},{waterUsed},{milkUsed},{electricityUsed},Success,{RemainingWaterL},{RemainingMilkL},{RemainingCoffeeBeans}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log($"[CoffeeLogger] Logged: {entry}");
    }

    public void LogDeniedAccess(string user, string room, DateTime time, float RemainingWaterL, float RemainingMilkL, float RemainingCoffeeBeans)
    {
        string entry = $"{time:dd.MM.yyyy HH:mm:ss},N/A,{user},{room},N/A,N/A,N/A,N/A,N/A,DeniedAccess,{RemainingWaterL},{RemainingMilkL},{RemainingCoffeeBeans}";
        File.AppendAllText(csvPath, entry + "\n");
        Debug.Log($"[CoffeeLogger] Access denied logged: {entry}");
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