using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.Networking;
using System.Collections;
using Python.Runtime;
using System.IO;
using System.Diagnostics;




public class HubManager : MonoBehaviour
{
    private string lastPredictionDate = "";
    [Header("UI References")]
    public GameObject hubUI;
    public TextMeshProUGUI timeText;
    public WarningManager warningManager;

    [Header("UI Panels")]
    public GameObject mainMenu;
    public GameObject contentArea;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;
    public Button backButton;

    [Header("Usage Panel")]
    public GameObject usagePanel;
    public TMP_InputField dailyInputField;
    public TMP_InputField monthlyInputField;
    public TextMeshProUGUI usageOutputText;
    public Button showDailyUsageButton;
    public Button showMonthlyUsageButton;

    private bool hubVisible = false;

    void Start()
    {
        SetHubActive(false);
        usagePanel.SetActive(false);
        showDailyUsageButton.onClick.AddListener(ShowDailySummary);
        showMonthlyUsageButton.onClick.AddListener(ShowMonthlySummary);
        backButton.onClick.AddListener(ReturnToMainMenu);
    }

    void Update()
    {
        HandleInput();
        UpdateTimeDisplay();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            hubVisible = !hubVisible;
            SetHubActive(hubVisible);
        }

        // ESC returns to menu or closes hub
        if (hubVisible && Input.GetKeyDown(KeyCode.Escape))
        {
            if (contentArea.activeSelf)
                ReturnToMainMenu();
            else
                ToggleHub();
        }
    }

    private void SetHubActive(bool isActive)
    {
        hubUI.SetActive(isActive);
        Time.timeScale = isActive ? 0f : 1f;

        Cursor.lockState = isActive ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isActive;

        // Default view when opening
        if (isActive)
        {
            mainMenu.SetActive(true);
            contentArea.SetActive(false);
        }
    }

    private void ToggleHub()
    {
        hubVisible = !hubVisible;
        SetHubActive(hubVisible);
    }

    private void UpdateTimeDisplay()
    {
        if (hubVisible && TimeManager.Instance != null)
        {
            System.DateTime gameTime = TimeManager.Instance.GetGameTime();
            timeText.text = $"{gameTime:dd.MM.yyyy HH:mm:ss}";
        }
    }



    public void OpenTariffs()
    {
        SetContent("Water and Electricity Tariffs(BS-Energy)", GetTariffText());
    }

    public void OpenWarningHistory()
    {
        titleText.text = "Warning History";
        List<string> allWarnings = WarningManager.Instance.GetWarningHistory();

        if (allWarnings.Count == 0)
            contentText.text = "No warnings recorded in this simulation.";
        else
            contentText.text = string.Join("\n\n", allWarnings);

        SetContent(titleText.text, contentText.text);
    }

    public void OpenUsage()
    {
        mainMenu.SetActive(false);
        contentArea.SetActive(false);
        usagePanel.SetActive(true);
    }

    private void SetContent(string title, string content)
    {
        titleText.text = title;
        contentText.text = content;

        mainMenu.SetActive(false);
        contentArea.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        contentArea.SetActive(false);
        usagePanel.SetActive(false);
        mainMenu.SetActive(true);
    }

    private string GetTariffText()
    {
        return
            "Water Tariffs:\n\n" +
            "<b>Annual Usage (m³)</b>        <b>Price (€/m³)</b>\n" +
            "0 – 150                               2.34\n" +
            "151 – 400                           2.40\n" +
            "401 – 10,000                      2.54\n" +
            "Over 10,000                       2.51\n\n" +
            "Electricity dynamic Tariff:\n\n" +
            "<b>Timestamp</b>                      <b>cent/kWh</b>\n" +
            "00:00 - 01:00                     16.35\n" +
            "01:00 - 02:00                     15.61\n" +
            "02:00 - 03:00                     14.98\n" +
            "03:00 - 04:00                     14.31\n" +
            "04:00 - 05:00                     14.44\n" +
            "05:00 - 06:00                     15.23\n" +
            "06:00 - 07:00                     16.27\n" +
            "07:00 - 08:00                     16.57\n" +
            "08:00 - 09:00                     16.16\n" +
            "09:00 - 10:00                     12.3\n" +
            "10:00 - 11:00                     5.49\n" +
            "11:00 - 12:00                     3.04\n" +
            "12:00 - 13:00                     2.87\n" +
            "13:00 - 14:00                     2.78\n" +
            "14:00 - 15:00                     2.63\n" +
            "15:00 - 16:00                     2.64\n" +
            "16:00 - 17:00                     3.02\n" +
            "17:00 - 18:00                     11.71\n" +
            "18:00 - 19:00                     15.65\n" +
            "19:00 - 20:00                     16.75\n" +
            "20:00 - 21:00                     19.68\n" +
            "21:00 - 22:00                     23.76\n" +
            "22:00 - 23:00                     18.73\n" +
            "23:00 - 00:00                     16.63\n";

    }

    public void ShowDailySummary()
    {
        string input = dailyInputField.text.Trim();

        if (!DateTime.TryParseExact(input, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
        {
            usageOutputText.text = "Invalid date. Use format: dd.MM.yyyy";
            return;
        }

        usageOutputText.text = ElectricityDataReader.GetUtilitySummary(date, false);
    }

    public void ShowMonthlySummary()
    {
        string input = monthlyInputField.text.Trim();

        if (!DateTime.TryParseExact("01." + input, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime monthDate))
        {
            usageOutputText.text = "Invalid month. Use format: MM.yyyy";
            return;
        }

        usageOutputText.text = ElectricityDataReader.GetUtilitySummary(monthDate, true);
    }



    public void OpenWeather()
    {
        try
        {
            System.DateTime gameTime = TimeManager.Instance.GetGameTime();
            string gameDate = gameTime.ToString("yyyy-MM-dd");
        string pythonExe;
        if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
        {
            string localAppData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            pythonExe = Path.Combine(localAppData, "Programs", "Python", "Python313", "python.exe");
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
        {
            pythonExe = "/Library/Frameworks/Python.framework/Versions/3.13/bin/python3"; // Oder nutze den exakten Pfad von `which python3`
        }
        else
        {
            SetContent("Water Predictions", " Plattform nicht unterstützt: " + Application.platform);
            return;
        }

            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string scriptRelativePath = Path.Combine(
                "Python", "AI_Wetter (1)", "AI_Wetter", "AI_Wetter", "Wetter", "src", "predict.py"
            );
            string scriptPath = Path.Combine(projectRoot, scriptRelativePath);

            UnityEngine.Debug.Log("Script Path: " + scriptPath);

            // ✅ Nur ausführen wenn sich das Datum geändert hat
            if (lastPredictionDate != gameDate)
            {
                lastPredictionDate = gameDate;
                UnityEngine.Debug.Log("📅 Neuer Game-Tag erkannt, führe Vorhersage aus: " + gameDate);

                if (!File.Exists(pythonExe))
                {
                    SetContent("Weather Predictions", $"❌ Python nicht gefunden:\n{pythonExe}");
                    return;
                }

                if (!File.Exists(scriptPath))
                {
                    SetContent("Weather Predictions", $"❌ predict.py nicht gefunden:\n{scriptPath}");
                    return;
                }

                ProcessStartInfo start = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"\"{scriptPath}\" \"{gameDate}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                string output, error;

                using (Process process = Process.Start(start))
                {
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                }

                UnityEngine.Debug.Log("🐍 Python Output:\n" + output);

                if (!string.IsNullOrEmpty(error))
                {
                    UnityEngine.Debug.LogWarning("⚠️ Python Error:\n" + error);
                    SetContent("Weather Predictions", "❌ Fehler beim Ausführen des Python-Skripts:\n" + error);
                    return;
                }

                UnityEngine.Debug.Log("✅ Vorhersage abgeschlossen für " + gameDate);
            }
            else
            {
                UnityEngine.Debug.Log("⏳ Kein neuer Game-Tag. Verwende vorhandene Vorhersage.");
            }

            // 🔁 CSV lesen
            string csvPath = Path.Combine(Application.streamingAssetsPath, "unity_weather_data.csv");

            if (!File.Exists(csvPath))
            {
                SetContent("Weather Predictions", "⚠️ CSV wurde nicht erzeugt:\n" + csvPath);
                return;
            }

            string[] lines = File.ReadAllLines(csvPath);
            if (lines.Length < 2)
            {
                SetContent("Weather Predictions", "⚠️ Wetterdatei ist leer.");
                return;
            }

            string[] headers = lines[0].Split(',');
            string[] values = lines[1].Split(',');

            string formatted = "";
            for (int i = 0; i < headers.Length && i < values.Length; i++)
            {
                string header = headers[i].Trim();
                string value = values[i].Trim();
                string symbol = GetIcon(header);
                formatted += $"<b>{symbol} {header}:</b> {value}\n";
            }

            SetContent("Weather Predictions", formatted);
        }
        catch (Exception ex)
        {
            SetContent("Weather Predictions", "❌ Fehler beim Starten von Python:\n" + ex.Message);
            UnityEngine.Debug.LogError("❌ Ausnahme:\n" + ex);
        }
    }

    private string GetIcon(string key)
    {
        return key switch
        {
            "tavg" => "🌡️",
            "tmin" => "❄️",
            "tmax" => "🔥",
            "tsun" => "☀️",
            "snow" => "🌨️",
            "Electricity_Usage_kWh" => "⚡",
            "estimated_cost_eur" => "💶",
            "prediction_date" => "📅",
            _ => "🔹"
        };
    }






    private string FormatWeatherJSON(string json)
    {
        try
        {
            var parsed = JsonUtility.FromJson<WeatherPrediction>(json);

            return $"<b>Prediction Date:</b> {parsed.prediction_date}\n" +
                   $"<b>Average Temp:</b> {parsed.tavg}°C\n" +
                   $"<b>Min Temp:</b> {parsed.tmin}°C\n" +
                   $"<b>Max Temp:</b> {parsed.tmax}°C\n" +
                   $"<b>Sunshine Hours:</b> {parsed.tsun}h\n" +
                   $"<b>Snowfall:</b> {parsed.snow}cm";
        }
        catch
        {
            return "⚠ Error parsing weather data.";
        }
    }

    [Serializable]
    private class WeatherPrediction
    {
        [field: SerializeField]
        public string prediction_date;
        public float tavg;
        public float tmin;
        public float tmax;
        public float tsun;
        public float snow;
    }


    private string lastElectricityPredictionDate = "";
    public void OpenElectricityPrediction()
    {
        try
        {
            System.DateTime gameTime = TimeManager.Instance.GetGameTime();
            string gameDate = gameTime.ToString("yyyy-MM-dd");
        string pythonExe;
        if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
        {
            string localAppData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            pythonExe = Path.Combine(localAppData, "Programs", "Python", "Python313", "python.exe");
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
        {
            pythonExe = "/Library/Frameworks/Python.framework/Versions/3.13/bin/python3"; // Oder nutze den exakten Pfad von `which python3`
        }
        else
        {
            SetContent("Water Predictions", " Plattform nicht unterstützt: " + Application.platform);
            return;
        }

            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string scriptRelativePath = Path.Combine(
                "Python", "AI_Wetter (1)", "AI_Wetter", "AI_Wetter", "Wetter", "src", "predict.py"
            );
            string scriptPath = Path.Combine(projectRoot, scriptRelativePath);

            UnityEngine.Debug.Log("Script Path: " + scriptPath);
            //  Nur bei neuem Tag starten
            if (lastElectricityPredictionDate != gameDate)
            {
                lastElectricityPredictionDate = gameDate;
                UnityEngine.Debug.Log("⚡ Neue Stromvorhersage starten für: " + gameDate);

                if (!File.Exists(pythonExe))
                {
                    SetContent("Electricity Prediction", $"❌ Python nicht gefunden:\n{pythonExe}");
                    return;
                }

                if (!File.Exists(scriptPath))
                {
                    SetContent("Electricity Prediction", $"❌ predict.py nicht gefunden:\n{scriptPath}");
                    return;
                }

                ProcessStartInfo start = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"\"{scriptPath}\" \"{gameDate}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                string output, error;

                using (Process process = Process.Start(start))
                {
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                }

                UnityEngine.Debug.Log("🐍 Python Output:\n" + output);

                if (!string.IsNullOrEmpty(error))
                {
                    UnityEngine.Debug.LogWarning("⚠️ Python Error:\n" + error);
                    SetContent("Electricity Prediction", "❌ Fehler beim Ausführen des Python-Skripts:\n" + error);
                    return;
                }

                UnityEngine.Debug.Log("✅ Stromvorhersage abgeschlossen.");
            }
            else
            {
                UnityEngine.Debug.Log("⚡ Stromvorhersage schon vorhanden. Kein neuer Aufruf.");
            }

            // 📄 CSV lesen (electricity_prediction.csv)
            string csvPath = Path.Combine(Application.streamingAssetsPath, "electricity_prediction.csv");

            if (!File.Exists(csvPath))
            {
                SetContent("Electricity Prediction", "⚠️ Datei nicht gefunden:\n" + csvPath);
                return;
            }

            string[] lines = File.ReadAllLines(csvPath);
            if (lines.Length < 2)
            {
                SetContent("Electricity Prediction", "⚠️ Datei leer.");
                return;
            }

            string[] headers = lines[0].Split(',');
            string[] values = lines[1].Split(',');

            string formatted = "";
            for (int i = 0; i < headers.Length && i < values.Length; i++)
            {
                string header = headers[i].Trim();
                string value = values[i].Trim();
                string symbol = GetIcon(header);
                formatted += $"<b>{symbol} {header}:</b> {value}\n";
            }

            SetContent("Electricity Prediction", formatted);
        }
        catch (Exception ex)
        {
            SetContent("Electricity Prediction", "❌ Fehler beim Starten von Python:\n" + ex.Message);
            UnityEngine.Debug.LogError("❌ Ausnahme:\n" + ex);
        }
    }
    
private string lastWaterPredictionDate = "";

public void OpenWaterPrediction()
{
    try
    {
        System.DateTime gameTime = TimeManager.Instance.GetGameTime();
        string gameDate = gameTime.ToString("yyyy-MM-dd");

        string pythonExe;

        if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
        {
            string localAppData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            pythonExe = Path.Combine(localAppData, "Programs", "Python", "Python313", "python.exe");
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
        {
            pythonExe = "/Library/Frameworks/Python.framework/Versions/3.13/bin/python3"; // Oder nutze den exakten Pfad von `which python3`
        }
        else
        {
            SetContent("Water Predictions", " Plattform nicht unterstützt: " + Application.platform);
            return;
        }


        // Build the script path dynamically relative to the Unity project
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string scriptRelativePath = Path.Combine("Python", "AI_Water_2", "AI_Water_2", "AI_Water_2", "AI_Water", "AI_Water", "AI_Water", "Water", "src", "predict.py");
        string scriptPath = Path.Combine(projectRoot, scriptRelativePath);

        UnityEngine.Debug.Log("Python Executable: " + pythonExe);
        UnityEngine.Debug.Log("Script Path: " + scriptPath);
        // Nur wenn neues Datum
        if (lastWaterPredictionDate != gameDate)
        {
            lastWaterPredictionDate = gameDate;

            if (!File.Exists(pythonExe))
            {
                SetContent("Water Predictions", $" Python nicht gefunden:\n{pythonExe}");
                return;
            }

            if (!File.Exists(scriptPath))
            {
                SetContent("Water Predictions", $" predict.py nicht gefunden:\n{scriptPath}");
                return;
            }

            ProcessStartInfo start = new ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{scriptPath}\" \"{gameDate}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(start))
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(error))
                {
                    UnityEngine.Debug.LogWarning(" Python Error:\n" + error);
                    SetContent("Water Predictions", " Fehler bei Python:\n" + error);
                    return;
                }
            }
        }

        string csvPath = Path.Combine(Application.streamingAssetsPath, "unity_water_data.csv");
        if (!File.Exists(csvPath))
        {
            SetContent("Water Predictions", " CSV wurde nicht erzeugt:\n" + csvPath);
            return;
        }

        string[] lines = File.ReadAllLines(csvPath);
        if (lines.Length < 2)
        {
            SetContent("Water Predictions", " Vorhersage-Datei ist leer.");
            return;
        }

        string[] headers = lines[0].Split(',');
        string[] values = lines[1].Split(',');

        string formatted = "";
        for (int i = 0; i < headers.Length && i < values.Length; i++)
        {
            string header = headers[i].Trim();
            string value = values[i].Trim();
            string symbol = GetIcon(header);
            formatted += $"<b>{symbol} {header}:</b> {value}\n";
        }

        SetContent("Water Predictions", formatted);
    }
    catch (Exception ex)
    {
        SetContent("Water Predictions", " Fehler beim Starten:\n" + ex.Message);
        UnityEngine.Debug.LogError(" Ausnahme:\n" + ex);
    }
}


}
