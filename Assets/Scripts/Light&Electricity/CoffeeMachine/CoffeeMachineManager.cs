using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class CoffeeMachineManager : MonoBehaviour
{
    // Maximum capacities of resources
    [Header("Maximum Capacity(liters/kgs)")]
    public float maxWater = 2f;
    public float maxMilk = 1f;
    public float maxBeans = 0.5f; // coffee beans in kg
    private float currentWater;
    private float currentMilk;
    private float currentBeans;

    // Resource usage per coffee type
    [Header("Usage per Type")]
    public float espressoWater = 0.03f;
    public float latteWater = 0.1f;
    public float latteMilk = 0.1f;
    public float cappuccinoWater = 0.08f;
    public float cappuccinoMilk = 0.12f;
    public float hotMilkOnly = 0.15f;

    // Logger references for resource usage
    [Header("Loggers")]
    public WaterLogger waterLogger;
    public ElectricityLogger electricityLogger;
    public CoffeeLogger coffeeLogger;
    public WarningManager warningManager;
    public FixtureStatusLogger fixtureStatus;

    // Particle effects for coffee and milk
    [Header("Particles")]
    public ParticleSystem coffeeParticle;
    public ParticleSystem milkParticle;
    public CoffeeBrewLabel brewLabel;

    // Brew durations in game and visual time
    [Header("Brew Timing")]
    public float coffeeBrewGameSeconds = 6f;    // Used for logging
    public float milkGameSeconds = 2f;
    public float visualCoffeeSeconds = 10f;     // Used for particle effects
    public float visualMilkSeconds = 5f;

    // Access control and cooldown
    [Header("Access")]
    public string[] allowedUsers = { "Tina", "Tim" };
    public float cooldownRealSeconds = 20f;
    private float lastBrewTime = -Mathf.Infinity;

    [Header("Filter Maintenance")]
    public int brewsSinceLastFilterReminder = 0;
    public int filterReminderThreshold = 20;

    // Store last denied attempts to avoid spam
    private Dictionary<string, float> deniedAccessTimestamps = new Dictionary<string, float>();
    public float deniedCooldown = 5f;

    private bool isBrewing = false;

    void Start()
    {
        RefillAll();    // Fill resources at the start
    }

    // Tries to start a brewing process based on user and rules
    public void TryStartBrew(string user)
    {
        // Prevent action if already brewing or in cooldown
        if (isBrewing || Time.time - lastBrewTime < cooldownRealSeconds)
            return;

        CoffeeType type;

         // Special rule for Tim Jr.
        if (user == "Tim Jr.")
        {
            // 10% chance to attempt unauthorized coffee
            if (UnityEngine.Random.value < 0.1f)
            {
                CoffeeType typeAttempt = DecideCoffeeType(user, TimeManager.Instance.GetGameTime().Hour);
                if (typeAttempt != CoffeeType.MilkOnly)
                {
                    DateTime currentGameTime = TimeManager.Instance.GetGameTime();
                    string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
                    string message = $"[{timestamp}] Access Denied: Tim Jr. isn't allowed to brew coffee!";
                    WarningManager.Instance?.ShowWarning(message);
                    LogAccessDenied(user);
                    return;
                }
            }

            // 90% case or fallback: allowed only Milk
            type = CoffeeType.MilkOnly;
        }

        else
        {
            // For allowed users: decide based on time of day and preference
            type = DecideCoffeeType(user, TimeManager.Instance.GetGameTime().Hour);
            if (!Array.Exists(allowedUsers, u => u == user))
            {
                LogAccessDenied(user);
                return;
            }
        }

        if (!CanBrew(type))
        {
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
            string message = $"[{timestamp}] Coffee Machine resources level is low!";
            WarningManager.Instance?.ShowWarning(message);
            Debug.Log("[CoffeeMachine] Ingredients insufficient. Refilling...");
            RefillAll();
        }

        if (ShouldRemindRefill(type))
        {
            Debug.Log("[CoffeeMachine] Reminder: Next cup will trigger refill.");
        }

        // Proceed to brew if allowed
        StartCoroutine(BrewCoffee(user, type));
    }

    // Log denied access attempts with cooldown
    private void LogAccessDenied(string user)
    {
        if (!deniedAccessTimestamps.ContainsKey(user) || Time.time - deniedAccessTimestamps[user] >= deniedCooldown)
        {
            deniedAccessTimestamps[user] = Time.time;
            Debug.Log($"[CoffeeMachine] Access denied for {user}.");
            coffeeLogger?.LogDeniedAccess(user, "Kitchen", TimeManager.Instance.GetGameTime(), currentWater, currentMilk, currentBeans);
        }
    }

    // Defines available coffee types
    public enum CoffeeType
    {
        Espresso,
        Latte,
        Cappuccino,
        MilkOnly
    }

    // Decides coffee type based on user and time
    private CoffeeType DecideCoffeeType(string user, int gameHour)
    {
        float r = UnityEngine.Random.value;

        if (user == "Tina")
        {
            if (gameHour < 10) return r < 0.7f ? CoffeeType.Latte : CoffeeType.Cappuccino;
            if (gameHour < 18) return r < 0.5f ? CoffeeType.Cappuccino : CoffeeType.Latte;
            return r < 0.6f ? CoffeeType.MilkOnly : CoffeeType.Latte;
        }
        else if (user == "Tim")
        {
            if (gameHour < 10) return r < 0.7f ? CoffeeType.Espresso : CoffeeType.Cappuccino;
            if (gameHour < 18) return r < 0.5f ? CoffeeType.Cappuccino : CoffeeType.Espresso;
            return r < 0.6f ? CoffeeType.Espresso : CoffeeType.Latte;
        }
        else
        {
            return CoffeeType.MilkOnly;
        }
    }

    // Checks if enough ingredients are available
    private bool CanBrew(CoffeeType type)
    {
        switch (type)
        {
            case CoffeeType.Espresso:
                return currentWater >= espressoWater && currentBeans >= 0.01f;
            case CoffeeType.Latte:
                return currentWater >= latteWater && currentMilk >= latteMilk && currentBeans >= 0.01f;
            case CoffeeType.Cappuccino:
                return currentWater >= cappuccinoWater && currentMilk >= cappuccinoMilk && currentBeans >= 0.01f;
            case CoffeeType.MilkOnly:
                return currentMilk >= hotMilkOnly;
            default: return false;
        }
    }

    // Checks if a refill should be reminded before next usage
    private bool ShouldRemindRefill(CoffeeType type)
    {
        switch (type)
        {
            case CoffeeType.Espresso:
                return currentWater <= espressoWater || currentBeans <= 0.01f;
            case CoffeeType.Latte:
                return currentWater <= latteWater || currentMilk <= latteMilk || currentBeans <= 0.01f;
            case CoffeeType.Cappuccino:
                return currentWater <= cappuccinoWater || currentMilk <= cappuccinoMilk || currentBeans <= 0.01f;
            case CoffeeType.MilkOnly:
                return currentMilk <= hotMilkOnly;
            default: return false;
        }
    }
    
     // Coroutine to simulate brewing process with logging
    private IEnumerator BrewCoffee(string user, CoffeeType type)
    {
        isBrewing = true;
        lastBrewTime = Time.time;

        DateTime startTime = TimeManager.Instance.GetGameTime();
        fixtureStatus?.LogStatus("Coffee Machine", "Kitchen", "ON", startTime);
        float waterUsed = 0f;
        float milkUsed = 0f;
        float electricityUsed = 100f;
        float visualDuration = 0f;

        // Subtract resources and define usage
        switch (type)
        {
            case CoffeeType.Espresso:
                currentWater -= espressoWater;
                currentBeans -= 0.01f;
                waterUsed = espressoWater;
                visualDuration = visualCoffeeSeconds;
                break;

            case CoffeeType.Latte:
                currentWater -= latteWater;
                currentMilk -= latteMilk;
                currentBeans -= 0.01f;
                waterUsed = latteWater;
                milkUsed = latteMilk;
                electricityUsed += 50f;
                visualDuration = visualCoffeeSeconds + visualMilkSeconds;
                break;

            case CoffeeType.Cappuccino:
                currentWater -= cappuccinoWater;
                currentMilk -= cappuccinoMilk;
                currentBeans -= 0.01f;
                waterUsed = cappuccinoWater;
                milkUsed = cappuccinoMilk;
                electricityUsed += 50f;
                visualDuration = visualCoffeeSeconds + visualMilkSeconds;
                break;

            case CoffeeType.MilkOnly:
                currentMilk -= hotMilkOnly;
                milkUsed = hotMilkOnly;
                electricityUsed += 30f;
                visualDuration = visualMilkSeconds;
                break;
        }

        // Simulate visual effects (particles)
        if (coffeeParticle != null && type != CoffeeType.MilkOnly)
        {
            coffeeParticle.Play();
            brewLabel.StartLabel(type.ToString());
            yield return new WaitForSeconds(visualCoffeeSeconds);
            coffeeParticle.Stop();
            brewLabel.StopLabel();
        }

        if (milkParticle != null && milkUsed > 0f)
        {
            brewLabel.StartLabel(type.ToString());
            milkParticle.Play();
            yield return new WaitForSeconds(visualMilkSeconds);
            milkParticle.Stop();
            brewLabel.StopLabel();
        }


        // Calculate end time (in-game)
        DateTime endTime = startTime.AddSeconds(coffeeBrewGameSeconds + (milkUsed > 0 ? milkGameSeconds : 0));

        // Log electricity and coffee usage (water is only logged on refill)
        electricityLogger?.LogElectricityUsage(startTime, endTime, "CoffeeMachine", "Kitchen", electricityUsed, "Player", user);
        coffeeLogger?.LogCoffeeUse(user, "Kitchen", type.ToString(), waterUsed, milkUsed, electricityUsed, startTime, endTime, currentWater, currentMilk, currentBeans);
        fixtureStatus?.LogStatus("Coffee Machine", "Kitchen", "OFF", endTime);

        Debug.Log($"[CoffeeMachine] {user} made a {type}. Remaining: Water={currentWater:F2}L, Milk={currentMilk:F2}L, Beans={currentBeans:F2}");

        if (!CanBrew(type))
        {
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
            string message = $"[{timestamp}] Coffee Machine: Refilled resources.";
            WarningManager.Instance?.ShowWarning(message);
            Debug.Log("[CoffeeMachine] Auto-refill triggered.");
            RefillAll();
        }

        brewsSinceLastFilterReminder++;

        if (brewsSinceLastFilterReminder >= filterReminderThreshold)
        {
            DateTime currentGameTime = TimeManager.Instance.GetGameTime();
            string timestamp = currentGameTime.ToString("dd.MM.yyyy HH:mm:ss");
            string message = $"[{timestamp}] Reminder: Please clean or replace the coffee filter.";
            WarningManager.Instance?.ShowWarning(message);
            brewsSinceLastFilterReminder = 0;
        }

        isBrewing = false;
    }

    // Refill all ingredients and log refill event
    public void RefillAll()
    {
        float waterAdded = maxWater - currentWater;
        float milkAdded = maxMilk - currentMilk;
        float beansAdded = maxBeans - currentBeans;

        currentWater = maxWater;
        currentMilk = maxMilk;
        currentBeans = maxBeans;

        DateTime refillTime = TimeManager.Instance.GetGameTime();

        Debug.Log($"[CoffeeMachine] Refilled all ingredients. Water: {waterAdded:F2}L, Milk: {milkAdded:F2}L, Beans: {beansAdded:F2}kg");

        // Only log if something was actually added
        if (waterLogger != null && waterAdded > 0f)
        {
            waterLogger.LogFlush(
                "CoffeeMachine_Refill",
                "Kitchen",
                waterAdded,
                "Auto",
                "System",
                refillTime,
                refillTime
            );
        }
    }
}