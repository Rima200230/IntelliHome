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
   
    public GameObject targetLight;
    public int playersInRoom = 0;
    public Light lightComponent;
    public ToD_Base timeOfDaySystem; //Referenz
    private float currentHour = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetLight == null){
            Debug.LogWarning("Target Light not assigned");
        }
        
        lightComponent = targetLight.GetComponent<Light>();
       
        if (timeOfDaySystem == null){
            Debug.LogWarning("TimeOfDay not assigned");
        }

    }


    void Update()
    {
        currentHour = timeOfDaySystem.Get_fCurrentHour;   
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player entered trigger!");
        if (other.CompareTag("Player")){
        playersInRoom++;
        }
        if((currentHour > 19 || currentHour < 5)){
            Debug.Log("Time: " + currentHour);
            TurnLightOn();
        }
        
    }

    void OnTriggerStay(Collider other)
    {
        if(lightComponent.enabled==false && (currentHour > 19 || currentHour < 5)){  
            Debug.Log("Time: " + currentHour);
            lightComponent.enabled=true;
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Player leaving");
        if (other.CompareTag("Player")){
            playersInRoom--;
            
        }

        if(playersInRoom==0){
            Debug.Log("Time: " + currentHour);
            StartCoroutine(TurnLightOff());
        }
        
    }

    void TurnLightOn (){
        
        Debug.Log("TurnLightOn");
        //var lightComponent = targetLight.GetComponent<Light>();
        lightComponent.enabled=true;
    }

    private IEnumerator TurnLightOff(){

        yield return new WaitForSeconds(2);

        Debug.Log("TurnLightOff");
       // var lightComponent = targetLight.GetComponent<Light>();
        lightComponent.enabled=false;
    }
}
