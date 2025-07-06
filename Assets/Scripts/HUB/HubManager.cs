using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class HubManager : MonoBehaviour
{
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

    public void OpenWeather()
    {
        SetContent("Weather Predictions", "Weather data from AI model goes here...");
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

}