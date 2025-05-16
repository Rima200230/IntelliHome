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
   
    public string roomName = "Default room"; //assign in ispector
    public string fixtureType = "Default light";
    public string triggerSource = "MotionSensor";

    public float powerUsagePerSecond = 0.0000167f; //60W bulb = 60 kWh/hour = 0,0000167 kWh/sec
    public ElectricityLogger electricityLogger;
    private DateTime lightOnTime;
    private bool isLightOn = false;


    public GameObject targetLight;
    public int playersInRoom = 0; //better to use private
    public Light lightComponent;
    private string currentTriggeredBy = "";
    //public ToD_Base timeOfDaySystem; //Referenz
    private float currentHour = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetLight == null){
            Debug.LogWarning($"[LightInteraction:{roomName}] Target Light not assigned");
        }
        
        lightComponent = targetLight.GetComponent<Light>();
       
        /*if (timeOfDaySystem == null){
            Debug.LogWarning("TimeOfDay not assigned");
        }*/

        if(TimeManager.Instance == null){
            Debug.LogWarning($"[LightInteraction:{roomName}] TimeManager not found!");
        }

    }


    void Update()
    {
        //currentHour = timeOfDaySystem.Get_fCurrentHour;   
        DateTime gameTime = TimeManager.Instance.GetGameTime();
        currentHour = gameTime.Hour + gameTime.Minute / 60f;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[LightInteraction:{roomName}] Player entered. Players in room: {playersInRoom}");

        if (other.CompareTag("Player")){
        playersInRoom++;
        currentTriggeredBy = other.name;
        }

        if(currentHour > 19 || currentHour < 5){
            Debug.Log($"LightInteraction:{roomName}] It's dark (hour:{currentHour:0.00}). Turning Light ON.");
            TurnLightOn();
        }
        
    }

    void OnTriggerStay(Collider other)
    {
        if(lightComponent.enabled==false && (currentHour > 19 || currentHour < 5)){  
            //Debug.Log("Time: " + currentHour);
            Debug.Log($"[LightInteraction:{roomName}] Player '{other.name}' still inside. Re-enabling light.");
            lightComponent.enabled=true;
            currentTriggeredBy = other.name;
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"[LightInteraction:{roomName}] Player '{other.name}' still inside. Re-enabling light.");
        if (other.CompareTag("Player")){
            playersInRoom--;
            
        }

        if(playersInRoom==0){
            Debug.Log($"[LightInteraction:{roomName}] Player '{other.name}' still inside. Re-enabling light.");
            StartCoroutine(TurnLightOff());
        }
        
    }

    void TurnLightOn (){
        
        //Debug.Log($"[LightInteraction:{roomName}] Light turned ON.");
        //var lightComponent = targetLight.GetComponent<Light>(); (was // before Sofiya's changes)

        if (isLightOn || lightComponent == null) return;

        lightComponent.enabled = true;
        isLightOn = true;
        lightOnTime = TimeManager.Instance.GetGameTime();

        Debug.Log($"[LightInteraction:{roomName}] Light turned ON at game time {lightOnTime:HH:mm:ss}.");
    }

    private IEnumerator TurnLightOff(){

        //Debug.Log($"[LightInteraction:{roomName}] Light turned OFF after delay.");
       // var lightComponent = targetLight.GetComponent<Light>(); (was // before Sofiya's changes)

        yield return new WaitForSeconds(2);

        if (!isLightOn || lightComponent == null) yield break;

        lightComponent.enabled = false;
        isLightOn = false;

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
