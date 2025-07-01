using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class WashingMachineManager : MonoBehaviour
{
    // Data structure representing a single washing mode
    [System.Serializable]
    public class WashMode
    {
        public string name;
        public float washMinutes;
        public float spinMinutes;
        public float dryMinutes;
        public float electricityWh;
        public float waterLiters;
        public float powderUsed;
        public float softenerUsed;
    }

    [Header("Wash Modes")]
    // List of possible washing programs (configured in Inspector)
    public List<WashMode> washModes;

    [Header("Resource Settings")]
    public float maxPowder = 100f;       // Max capacity for detergent
    public float maxSoftener = 50f;      // Max capacity for softener
    private float currentPowder;         // Internal tracker for detergent level
    private float currentSoftener;       // Internal tracker for softener level
    public float refillThreshold = 5f;   // Not used yet (but useful for warnings or UI)

    [Header("Maintenance")]
    public int cyclesSinceLastFilterReminder = 0;
    public int filterReminderThreshold = 10;

    [Header("Operation")]
    public int maxCyclesPerDay = 2;      // Max allowed cycles in one in-game day
    public float cooldownMinutes = 120f; // Required cooldown between cycles (game time)

    private int cyclesToday = 0;
    private DateTime lastCycleTime;
    private int lastCycleDay = -1;
    private bool isRunning = false;

    [Header("References")]
    public WashingMachineLabel label;                     // label above machine
    public ElectricityLogger electricityLogger;
    public WaterLogger waterLogger;
    public FixtureStatusLogger fixtureStatusLogger;
    public WashingMachineResourceLogger resourceLogger;
    public WarningManager warningManager;

    void Start()
    {
        RefillAllResources(); // Fill detergent and softener at simulation start
    }

    void Update()
    {
        DateTime now = TimeManager.Instance.GetGameTime();

        // Reset daily count when new day begins
        if (now.Day != lastCycleDay)
        {
            cyclesToday = 0;
            lastCycleDay = now.Day;
        }

        if (isRunning) return;

        // Quiet hours: 22:00 - 06:00 → no washing allowed
        if (now.Hour >= 22 || now.Hour < 6) return;

        // Wait for cooldown to expire
        if ((now - lastCycleTime).TotalMinutes < cooldownMinutes) return;

        // Only allow max X sessions per day
        if (cyclesToday >= maxCyclesPerDay) return;

        // Random decision to start cycle (very low probability per frame)
        if (UnityEngine.Random.value < 0.002f)
        {
            WashMode mode = washModes[UnityEngine.Random.Range(0, washModes.Count)];
            StartCoroutine(RunCycle(mode));
        }
    }

    // Main washing cycle coroutine (runs asynchronously)
    private IEnumerator RunCycle(WashMode mode)
    {
        isRunning = true;
        lastCycleTime = TimeManager.Instance.GetGameTime();
        cyclesToday++;

        DateTime startTime = lastCycleTime;

        // Check resources before starting
        if (!HasEnoughResources(mode))
        {
            RefillAllResources();
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
            string message = $"[{timestamp}] Reminder: Washing machine detergent or softener is running low.";
            WarningManager.Instance?.ShowWarning(message);
            message = $"[{timestamp}] Washing Machine: Refilled resources.";
            WarningManager.Instance?.ShowWarning(message);
            Debug.Log("[WashingMachine] Refilled resources.");
        }

        // Log machine ON
        LogStatus("ON", startTime);

        // Washing Phase
        label?.StartLabel($"Washing ({mode.name})");
        yield return new WaitForSeconds(TimeManager.Instance.GameSecondsToReal(mode.washMinutes * 60));

        // Spinning Phase
        label?.StartLabel("Spinning");
        yield return new WaitForSeconds(TimeManager.Instance.GameSecondsToReal(mode.spinMinutes * 60));

        // Drying Phase
        label?.StartLabel("Drying");
        yield return new WaitForSeconds(TimeManager.Instance.GameSecondsToReal(mode.dryMinutes * 60));

        label?.StopLabel(); // Hide label when done

        DateTime endTime = TimeManager.Instance.GetGameTime();

        // Deduct used resources
        currentPowder -= mode.powderUsed;
        currentSoftener -= mode.softenerUsed;

        // Log electricity, water, and fixture state
        electricityLogger?.LogElectricityUsage(startTime, endTime, "WashingMachine", "Bathroom", mode.electricityWh, "Auto", "System");
        waterLogger?.LogFlush("WashingMachine", "Bathroom", mode.waterLiters, "Auto", "System", startTime, endTime);
        fixtureStatusLogger?.LogStatus("WashingMachine", "Bathroom", "OFF", endTime);
        resourceLogger?.LogResources(mode.name, mode.powderUsed, mode.softenerUsed, currentPowder, currentSoftener, endTime);

        Debug.Log($"[WashingMachine] Cycle finished. {mode.name}, Electricity: {mode.electricityWh} Wh, Water: {mode.waterLiters}L");

        cyclesSinceLastFilterReminder++;
        if (cyclesSinceLastFilterReminder >= filterReminderThreshold)
        {
            string timestamp = TimeManager.Instance.GetGameTime().ToString("dd.MM.yyyy HH:mm:ss");
            WarningManager.Instance?.ShowWarning($"[{timestamp}] Please clean the washing machine filter.");
            cyclesSinceLastFilterReminder = 0;
        }

        isRunning = false;
    }

    // Check if enough powder and softener is available
    private bool HasEnoughResources(WashMode mode)
    {
        return currentPowder >= mode.powderUsed && currentSoftener >= mode.softenerUsed;
    }

    // Auto-refill detergent and softener
    private void RefillAllResources()
    {
        currentPowder = maxPowder;
        currentSoftener = maxSoftener;
    }

    // Log ON/OFF status in the fixture status log
    private void LogStatus(string status, DateTime time)
    {
        fixtureStatusLogger?.LogStatus("WashingMachine", "Bathroom", status, time);
    }
}