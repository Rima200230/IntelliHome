using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class ElectricityDataReader
{
    private static string electricityPath => Path.Combine(Application.persistentDataPath, "electricity_log.csv");
    private static string waterPath => Path.Combine(Application.persistentDataPath, "water_log.csv");

    private static readonly Dictionary<int, float> hourlyTariffs = new Dictionary<int, float>
    {
        { 0, 16.35f }, { 1, 15.61f }, { 2, 14.98f }, { 3, 14.31f },
        { 4, 14.44f }, { 5, 15.23f }, { 6, 16.27f }, { 7, 16.57f },
        { 8, 16.16f }, { 9, 12.3f },  {10, 5.49f },  {11, 3.04f },
        {12, 2.87f },  {13, 2.78f },  {14, 2.63f },  {15, 2.64f },
        {16, 3.02f },  {17, 11.71f }, {18, 15.65f }, {19, 16.75f },
        {20, 19.68f }, {21, 23.76f }, {22, 18.73f }, {23, 16.63f }
    };

    private const float CO2_PER_KWH_KG = 0.4f; // estimate

    public static string GetUtilitySummary(DateTime targetDate, bool isMonthly)
    {
        string electricitySummary = GetElectricitySummary(targetDate, isMonthly);
        string waterSummary = GetWaterSummary(targetDate, isMonthly);

        return electricitySummary + "\n\n" + waterSummary;
    }

    public static string GetElectricitySummary(DateTime targetDate, bool isMonthly)
    {
        if (!File.Exists(electricityPath)) return "No electricity log file found.";

        string[] lines = File.ReadAllLines(electricityPath);
        if (lines.Length <= 1) return "No electricity logs yet.";

        float totalKWh = 0f;
        float totalCost = 0f;

        Dictionary<string, float> userConsumption = new();
        Dictionary<string, float> fixtureConsumption = new();

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');

            if (parts.Length < 7) continue;

            if (!DateTime.TryParseExact(parts[0], "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTime))
                continue;

            if (!float.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out float wh)) continue;

            if (isMonthly)
            {
                if (startTime.Year != targetDate.Year || startTime.Month != targetDate.Month) continue;
            }
            else
            {
                if (startTime.Date != targetDate.Date) continue;
            }

            float kWh = wh / 1000f;
            int hour = startTime.Hour;
            float priceCent = hourlyTariffs.ContainsKey(hour) ? hourlyTariffs[hour] : 20f;
            float euro = kWh * (priceCent / 100f);

            totalKWh += kWh;
            totalCost += euro;

            string triggeredBy = parts[6].Trim();
            if (!userConsumption.ContainsKey(triggeredBy)) userConsumption[triggeredBy] = 0f;
            userConsumption[triggeredBy] += kWh;

            string fixtureKey = $"{parts[2]} ({parts[3]})";
            if (!fixtureConsumption.ContainsKey(fixtureKey)) fixtureConsumption[fixtureKey] = 0f;
            fixtureConsumption[fixtureKey] += kWh;
        }

        string timeLabel = isMonthly ? targetDate.ToString("MMMM yyyy") : targetDate.ToString("dd.MM.yyyy");

        string topUser = userConsumption.Count > 0
            ? $"Most electricity used by: <b>{GetMaxKey(userConsumption)}</b> ({userConsumption[GetMaxKey(userConsumption)]:F2} kWh)"
            : "No user activity.";

        string topFixture = fixtureConsumption.Count > 0
            ? $"Highest-consuming device: <b>{GetMaxKey(fixtureConsumption)}</b> ({fixtureConsumption[GetMaxKey(fixtureConsumption)]:F2} kWh)"
            : "No fixture activity.";

        float estimatedCO2 = totalKWh * CO2_PER_KWH_KG;

        return
            $"<b>Electricity Summary for {timeLabel}</b>\n\n" +
            $"Total usage: <b>{totalKWh:F2} kWh</b>\n" +
            $"{topUser}\n" +
            $"{topFixture}\n" +
            $"Estimated cost: <b>{totalCost:F2} €</b>\n" +
            $"Estimated carbon footprint: <b>{estimatedCO2:F2} kg CO2</b>";
    }

    private static string GetWaterSummary(DateTime targetDate, bool isMonthly)
    {
        if (!File.Exists(waterPath)) return "No water log file found.";

        string[] lines = File.ReadAllLines(waterPath);
        if (lines.Length <= 1) return "No water logs yet.";

        float totalLiters = 0f;
        Dictionary<string, float> userUsage = new();
        Dictionary<string, float> fixtureUsage = new();

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');

            if (parts.Length < 7) continue;

            if (!DateTime.TryParseExact(parts[0], "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTime))
                continue;

            if (!float.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out float liters)) continue;

            if (isMonthly)
            {
                if (startTime.Year != targetDate.Year || startTime.Month != targetDate.Month) continue;
            }
            else
            {
                if (startTime.Date != targetDate.Date) continue;
            }

            totalLiters += liters;

            string triggeredBy = parts[6].Trim();
            if (!userUsage.ContainsKey(triggeredBy)) userUsage[triggeredBy] = 0f;
            userUsage[triggeredBy] += liters;

            string fixtureKey = $"{parts[2]} ({parts[3]})";
            if (!fixtureUsage.ContainsKey(fixtureKey)) fixtureUsage[fixtureKey] = 0f;
            fixtureUsage[fixtureKey] += liters;
        }

        float totalM3 = totalLiters / 1000f;
        float price = GetWaterCost(totalM3);

        string timeLabel = isMonthly ? targetDate.ToString("MMMM yyyy") : targetDate.ToString("dd.MM.yyyy");

        string topUser = userUsage.Count > 0
            ? $"Most water used by: <b>{GetMaxKey(userUsage)}</b> ({userUsage[GetMaxKey(userUsage)] / 1000f:F2} m³)"
            : "No user activity.";

        string topFixture = fixtureUsage.Count > 0
            ? $"Highest-consuming fixture: <b>{GetMaxKey(fixtureUsage)}</b> ({fixtureUsage[GetMaxKey(fixtureUsage)] / 1000f:F2} m³)"
            : "No fixture activity.";

        return
            $"<b>Water Summary for {timeLabel}</b>\n\n" +
            $"Total usage: <b>{totalM3:F2} m³</b>\n" +
            $"{topUser}\n" +
            $"{topFixture}\n" +
            $"Estimated cost: <b>{price:F2} €</b>";
    }

    private static float GetWaterCost(float m3)
    {
        float rate = 0f;
        if (m3 <= 150f)
            rate = 2.34f;
        else if (m3 <= 400f)
            rate = 2.40f;
        else if (m3 <= 10000f)
            rate = 2.54f;
        else
            rate = 2.51f;

        return m3 * rate;
    }

    private static string GetMaxKey(Dictionary<string, float> dict)
    {
        string maxKey = "";
        float maxValue = -1;
        foreach (var kvp in dict)
        {
            if (kvp.Value > maxValue)
            {
                maxValue = kvp.Value;
                maxKey = kvp.Key;
            }
        }
        return maxKey;
    }
}