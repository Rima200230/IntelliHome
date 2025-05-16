using UnityEngine;
using System;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public DateTime gameTime = new DateTime(2025, 1, 1, 0, 0, 0);
    public float secondsPerGameDay = 600f; // 10 minutes real time = 1 game day

    private float timeAccumulator = 0f;
    private int lastLoggedHour = -1; // Track last logged game hour

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        timeAccumulator += Time.deltaTime;
        float gameSecondsPerRealSecond = 86400f / secondsPerGameDay; // 86400s = 24h
        float gameSecondsToAdd = Time.deltaTime * gameSecondsPerRealSecond;

        gameTime = gameTime.AddSeconds(gameSecondsToAdd);

        // Log every in-game hour change
        if (gameTime.Hour != lastLoggedHour)
        {
            lastLoggedHour = gameTime.Hour;
            Debug.Log($"[TimeManager] Game Time: {gameTime:dd.MM.yyyy HH:mm:ss}");
        }
    }

    public DateTime GetGameTime()
    {
        return gameTime;
    }
}