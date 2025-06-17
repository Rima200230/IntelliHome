using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class OvenManager : MonoBehaviour
{
    [Header("Device Configuration")]
    public string fixture_name = "Oven"; // Name of the fixture, used for logging

    // Structure representing a cookable dish
    [System.Serializable]
    public class Dish
    {
        public string name;                // Name of the dish
        public float preheatMinutes;       // Game-time minutes required to preheat
        public float cookMinutes;          // Game-time minutes required to cook
        public float electricityWh;        // Electricity usage in watt
        public float waterLiters = 0f;     // Water usage in liters (optional, for some dishes)
    }

    [Header("Dish Configuration")]
    public List<Dish> dishes; // List of available dishes that can be cooked

    [Header("Operation Settings")]
    public float cooldownGameMinutes = 30f; // Minimum time between cooking sessions
    public int maxSessionsPerDay = 3;       // Max allowed cooking sessions per in-game day

    [Header("Logging & Display")]
    public ElectricityLogger electricityLogger; // Logger to track electricity usage
    public WaterLogger waterLogger;             // Logger to track water usage
    public OvenLabel ovenLabel;                 // Label UI above oven/stove (shows cooking status)

    // Internal state tracking
    private DateTime lastCookTime;   // Last time something was cooked
    private int sessionsToday = 0;   // Counter of daily cook sessions
    private int lastCookedDay = -1;  // Track to reset counter on new day
    private bool isRunning = false;  // Is an active cooking process running?

    void Update()
    {
        DateTime now = TimeManager.Instance.GetGameTime();

        // Reset session count at the start of a new in-game day
        if (now.Day != lastCookedDay)
        {
            sessionsToday = 0;
            lastCookedDay = now.Day;
        }

        // Prevent overlapping processes
        if (isRunning) return;

        // Ensure cooking happens only between 6:00 and 24:00
        if (now.Hour < 6 || now.Hour >= 24) return;

        // Enforce cooldown between sessions
        if ((now - lastCookTime).TotalMinutes < cooldownGameMinutes) return;

        // Limit number of cooking sessions per day
        if (sessionsToday >= maxSessionsPerDay) return;

        // Random chance to trigger cooking process
        if (UnityEngine.Random.value < 0.005f)
        {
            Dish selected = dishes[UnityEngine.Random.Range(0, dishes.Count)];
            StartCoroutine(CookDish(selected));
        }
    }

    // Coroutine to simulate the entire cooking process for a selected dish
    private IEnumerator CookDish(Dish dish)
    {
        isRunning = true;
        lastCookTime = TimeManager.Instance.GetGameTime();
        sessionsToday++;

        Debug.Log($"{fixture_name} Starting {dish.name} at {lastCookTime:HH:mm}");

        // Convert preheat and cook times to real seconds based on game speed
        float realPreheatTime = TimeManager.Instance.GameSecondsToReal(dish.preheatMinutes * 60);
        float realCookTime = TimeManager.Instance.GameSecondsToReal(dish.cookMinutes * 60);

        // Preheating phase
        ovenLabel?.StartLabel($"Preheating for {dish.name}");
        Debug.Log($"{fixture_name}: Preheating for {dish.preheatMinutes} game minutes ≈ {realPreheatTime:F1}s real");
        yield return new WaitForSeconds(realPreheatTime);

        // Cooking phase
        ovenLabel?.StartLabel($"Cooking {dish.name}");
        Debug.Log($"{fixture_name}: Cooking for {dish.cookMinutes} game minutes ≈ {realCookTime:F1}s real");
        yield return new WaitForSeconds(realCookTime);

        // Done
        ovenLabel?.StopLabel();

        DateTime endTime = TimeManager.Instance.GetGameTime();

        // Log electricity usage
        electricityLogger?.LogElectricityUsage(
            lastCookTime, endTime, fixture_name, "Kitchen", dish.electricityWh, "Auto", "System"
        );

        // Log water usage if applicable
        if (dish.waterLiters > 0f && waterLogger != null)
        {
            waterLogger.LogFlush(
                fixture_name, "Kitchen", dish.waterLiters, "Auto", "System", lastCookTime, endTime
            );
        }

        Debug.Log($"{fixture_name}: Finished {dish.name}. Logged {dish.electricityWh} Wh");

        isRunning = false;
    }
}