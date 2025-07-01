using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WarningManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject warningPanel;
    public TextMeshProUGUI warningText;
    public Button closeButton;
    public float autoCloseSeconds = 5f;

    [Header("Cooldown Settings")]
    public float displayCooldownSeconds = 1.5f;

    private Queue<string> warningQueue = new Queue<string>();
    private bool isDisplaying = false;
    private List<string> warningHistory = new List<string>();

    public static WarningManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;

        warningPanel.SetActive(false);
        closeButton.onClick.AddListener(CloseCurrentWarning);
    }

    public void ShowWarning(string message)
    {
        warningHistory.Add(message);
        warningQueue.Enqueue(message);

        if (!isDisplaying)
            DisplayNextWarning();
    }

    private void DisplayNextWarning()
    {
        if (warningQueue.Count == 0)
        {
            isDisplaying = false;
            warningPanel.SetActive(false);
            return;
        }

        string nextMessage = warningQueue.Dequeue();
        warningText.text = nextMessage;
        warningPanel.SetActive(true);
        isDisplaying = true;

        // Auto-close after delay
        Invoke(nameof(CloseCurrentWarning), autoCloseSeconds);
    }

    public void CloseCurrentWarning()
    {
        CancelInvoke(nameof(CloseCurrentWarning));
        warningPanel.SetActive(false);
        isDisplaying = false;
        Invoke(nameof(DisplayNextWarning), displayCooldownSeconds); // Show next in queue if exists
    }

    public List<string> GetWarningHistory()
    {
        return new List<string>(warningHistory);
    }
}