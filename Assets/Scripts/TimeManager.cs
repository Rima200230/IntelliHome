using UnityEngine;
using System;

public class TimeManager : MonoBehaviour
{
    // Singleton instance for global access
    public static TimeManager Instance;

    [Header("Start Date and Time (set in Inspector)")]
    [SerializeField] private int startYear = 2025;
    [SerializeField] private int startMonth = 1;
    [SerializeField] private int startDay = 1;
    [SerializeField] private int startHour = 0;
    [SerializeField] private int startMinute = 0;
    [SerializeField] private int startSecond = 0;

    [Header("Time Scaling Settings")]
    [Tooltip("How many real-time seconds one full in-game day lasts")]
    [SerializeField] private float secondsPerGameDay = 600f; // Default: 10 min = 1 game day

    // Current in-game time
    public DateTime gameTime;

    // Internal variables
    private float timeAccumulator = 0f;
    private int lastLoggedHour = -1; // Track last logged game hour

    void Awake()
    {
        // Singleton pattern to ensure only one instance
        if (Instance == null)
        {
            Instance = this;
            // Initialize gameTime using the serialized values
            gameTime = new DateTime(startYear, startMonth, startDay, startHour, startMinute, startSecond);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Accumulate real-time seconds
        timeAccumulator += Time.deltaTime;

        // Convert real time to game time based on configured day duration
        float gameSecondsPerRealSecond = 86400f / secondsPerGameDay; // 86400s = 24h
        float gameSecondsToAdd = Time.deltaTime * gameSecondsPerRealSecond;

        // Update in-game time
        gameTime = gameTime.AddSeconds(gameSecondsToAdd);

        // Log a message only when in-game hour changes
        if (gameTime.Hour != lastLoggedHour)
        {
            lastLoggedHour = gameTime.Hour;
            Debug.Log($"[TimeManager] Game Time: {gameTime:dd.MM.yyyy HH:mm:ss}");
        }
    }

    // Returns the current in-game time
    public DateTime GetGameTime()
    {
        return gameTime;
    }

    // Converts game seconds to real seconds based on the time scale
    public float GameSecondsToReal(float gameSeconds)
    {
        return gameSeconds / (86400f / secondsPerGameDay); // 86400 = 24 hours in seconds
    }
}