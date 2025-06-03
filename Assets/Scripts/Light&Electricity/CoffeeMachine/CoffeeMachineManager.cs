using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class CoffeeMachineManager : MonoBehaviour
{
    [Header("Maximum Capacity(liters / units)")]
    public float maxWater = 2f;
    public float maxMilk = 1f;
    public float maxBeans = 0.5f; // in kg
    private float currentWater;
    private float currentMilk;
    private float currentBeans;

    [Header("Usage per Type")]
    public float espressoWater = 0.03f;
    public float latteWater = 0.1f;
    public float latteMilk = 0.1f;
    public float cappuccinoWater = 0.08f;
    public float cappuccinoMilk = 0.12f;
    public float hotMilkOnly = 0.15f;

    [Header("Loggers")]
    public WaterLogger waterLogger;
    public ElectricityLogger electricityLogger;
    public CoffeeLogger coffeeLogger;

    [Header("Particles")]
    public ParticleSystem coffeeParticle;
    public ParticleSystem milkParticle;

    [Header("Brew Timing")]
    public float coffeeBrewGameSeconds = 6f;
    public float milkGameSeconds = 2f;
    public float visualCoffeeSeconds = 10f;
    public float visualMilkSeconds = 5f;

    [Header("Access")]
    public string[] allowedUsers = { "Tina", "Tim" };
    public float cooldownRealSeconds = 20f;
    private float lastBrewTime = -Mathf.Infinity;

    private Dictionary<string, float> deniedAccessTimestamps = new Dictionary<string, float>();
    public float deniedCooldown = 5f;

    private bool isBrewing = false;

    void Start()
    {
        RefillAll();
    }

    public void TryStartBrew(string user)
{
    if (isBrewing || Time.time - lastBrewTime < cooldownRealSeconds)
        return;

    CoffeeType type;

        if (user == "Tim Jr.")
        {
            // 10% chance: try unauthorized coffee
            if (UnityEngine.Random.value < 0.1f)
            {
                CoffeeType typeAttempt = DecideCoffeeType(user, TimeManager.Instance.GetGameTime().Hour);
                if (typeAttempt != CoffeeType.MilkOnly)
                {
                    LogAccessDenied(user);
                    return;
                }
            }

            // 90% or fallback: MilkOnly allowed
            type = CoffeeType.MilkOnly;
        }

        else
        {
            // For Tina and Tim
            type = DecideCoffeeType(user, TimeManager.Instance.GetGameTime().Hour);
            if (!Array.Exists(allowedUsers, u => u == user))
            {
                LogAccessDenied(user);
                return;
            }
        }

    if (!CanBrew(type))
    {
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

    private void LogAccessDenied(string user)
    {
        if (!deniedAccessTimestamps.ContainsKey(user) || Time.time - deniedAccessTimestamps[user] >= deniedCooldown)
        {
            deniedAccessTimestamps[user] = Time.time;
            Debug.Log($"[CoffeeMachine] Access denied for {user}.");
            coffeeLogger?.LogDeniedAccess(user, "Kitchen", TimeManager.Instance.GetGameTime());
        }
    }

    public enum CoffeeType
    {
        Espresso,
        Latte,
        Cappuccino,
        MilkOnly
    }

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

    private IEnumerator BrewCoffee(string user, CoffeeType type)
    {
        isBrewing = true;
        lastBrewTime = Time.time;

        DateTime startTime = TimeManager.Instance.GetGameTime();
        float waterUsed = 0f;
        float milkUsed = 0f;
        float electricityUsed = 0.1f;
        float visualDuration = 0f;

        // Start brewing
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
                electricityUsed += 0.05f;
                visualDuration = visualCoffeeSeconds + visualMilkSeconds;
                break;

            case CoffeeType.Cappuccino:
                currentWater -= cappuccinoWater;
                currentMilk -= cappuccinoMilk;
                currentBeans -= 0.01f;
                waterUsed = cappuccinoWater;
                milkUsed = cappuccinoMilk;
                electricityUsed += 0.05f;
                visualDuration = visualCoffeeSeconds + visualMilkSeconds;
                break;

            case CoffeeType.MilkOnly:
                currentMilk -= hotMilkOnly;
                milkUsed = hotMilkOnly;
                electricityUsed += 0.03f;
                visualDuration = visualMilkSeconds;
                break;
        }

        if (coffeeParticle != null && type != CoffeeType.MilkOnly)
        {
            coffeeParticle.Play();
            yield return new WaitForSeconds(visualCoffeeSeconds);
            coffeeParticle.Stop();
        }

        if (milkParticle != null && milkUsed > 0f)
        {
            milkParticle.Play();
            yield return new WaitForSeconds(visualMilkSeconds);
            milkParticle.Stop();
        }

        DateTime endTime = startTime.AddSeconds(coffeeBrewGameSeconds + (milkUsed > 0 ? milkGameSeconds : 0));

       /*if (waterLogger != null && waterUsed > 0)
        {
            waterLogger.LogFlush("CoffeeMachine", "Kitchen", waterUsed + milkUsed, "Player", user, startTime, endTime);
        }*/

        electricityLogger?.LogElectricityUsage(startTime, endTime, "CoffeeMachine", "Kitchen", electricityUsed, "Player", user);
        coffeeLogger?.LogCoffeeUse(user, "Kitchen", type.ToString(), waterUsed, milkUsed, electricityUsed, startTime, endTime);

        Debug.Log($"[CoffeeMachine] {user} made a {type}. Remaining: Water={currentWater:F2}L, Milk={currentMilk:F2}L, Beans={currentBeans:F2}");

        if (!CanBrew(type))
        {
            Debug.Log("[CoffeeMachine] Auto-refill triggered.");
            RefillAll();
        }

        isBrewing = false;
    }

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