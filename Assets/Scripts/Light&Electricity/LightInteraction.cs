using System.Collections.Specialized;
using Unity.Multiplayer.Center.Common.Analytics;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.AI;
using System;

public class LightInteraction : MonoBehaviour
{
    [Header("Settings")]
    public string roomName = "Default room";           // Room name for identification
    public string fixtureType = "Default light";       // Type of the lamp
    public string triggerSource = "MotionSensor";      

    [Header("Power Consumption")]
    public float powerUsagePerSecond = 0.0000167f;     // kWh per second (for 60W Lamp)

    [Header("References")]
    public GameObject targetLight;                     
    public ElectricityLogger electricityLogger;        // Logger for electricity measurment
    public float currentHour = 0;
    
    private Light lightComponent;
    private DateTime lightOnTime;
    private bool isLightOn = false;
    public int playersInRoom = 0;
    private string currentTriggeredBy = "";
    private Coroutine turnOffCoroutine;
    
    void Start()
    {
        
        if (targetLight == null)
        {
            Debug.LogWarning($"[LightInteraction:{roomName}] Target Light not assigned");
            return;
        }

        lightComponent = targetLight.GetComponent<Light>();
        if (lightComponent == null)
        {
            Debug.LogWarning($"[LightInteraction:{roomName}] No Light component found on targetLight.");
        }

        if (TimeManager.Instance == null)
        {
            Debug.LogWarning($"[LightInteraction:{roomName}] TimeManager not found!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playersInRoom++;
        currentTriggeredBy = other.name;

        // Zeit nur beim Betreten abfragen
        DateTime gameTime = TimeManager.Instance.GetGameTime();
        currentHour = gameTime.Hour + gameTime.Minute / 60f;

        // Ausschaltvorgang abbrechen, falls noch aktiv
        if (turnOffCoroutine != null)
        {
            StopCoroutine(turnOffCoroutine);
            turnOffCoroutine = null;
            Debug.Log($"[LightInteraction:{roomName}] Reentry detected, canceling scheduled light off.");
        }

        if ((currentHour < 8 || currentHour > 17) && currentHour > 0 && currentHour > 8)
        {
            Debug.Log($"[LightInteraction:{roomName}] It's dark (hour:{currentHour:0.00}). Turning Light ON.");
            TurnLightOn();
        }
        
    }
   
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playersInRoom--;

        if (playersInRoom <= 0)
        {
            Debug.Log($"[LightInteraction:{roomName}] Last player left. Scheduling light off.");
            turnOffCoroutine = StartCoroutine(TurnLightOff());
        }
    }

    private void TurnLightOn()
    {
        if (isLightOn || lightComponent == null) return;

        lightComponent.enabled = true;
        isLightOn = true;
        lightOnTime = TimeManager.Instance.GetGameTime();

        Debug.Log($"[LightInteraction:{roomName}] Light turned ON at game time {lightOnTime:HH:mm:ss}.");
    }

    private IEnumerator TurnLightOff()
    {
        yield return new WaitForSeconds(5);

        if (playersInRoom > 0)
        {
            Debug.Log($"[LightInteraction:{roomName}] Players returned during delay. Light stays on.");
            yield break;
        }

        if (!isLightOn || lightComponent == null) yield break;

        lightComponent.enabled = false;
        isLightOn = false;
        turnOffCoroutine = null;

        DateTime lightOffTime = TimeManager.Instance.GetGameTime();
        TimeSpan duration = lightOffTime - lightOnTime;

        float powerUsed = Mathf.Round((float)(duration.TotalSeconds * powerUsagePerSecond * 1000f) * 1000f) / 1000f;

        Debug.Log($"[LightInteraction:{roomName}] Light turned OFF at {lightOffTime:HH:mm:ss} | Duration: {duration.TotalSeconds:F1}s | Power: {powerUsed} Wh");

        if (electricityLogger != null)
        {
            electricityLogger.LogElectricityUsage(
                lightOnTime,
                lightOffTime,
                fixtureType,
                roomName,
                powerUsed,
                triggerSource,
                currentTriggeredBy
            );
        }
    }
}