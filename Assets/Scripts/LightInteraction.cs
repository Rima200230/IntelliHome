using System.Collections.Specialized;
using Unity.Multiplayer.Center.Common.Analytics;
using Unity.VisualScripting;
using UnityEngine;

public class LightInteraction : MonoBehaviour
{
    public GameObject player;
    public GameObject targetLight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player == null)
            Debug.LogWarning("Player not assigned in LightInteraction!");

        if (targetLight == null)
            Debug.LogWarning("Target Light not assigned in LightInteraction!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("🎉 Player entered trigger!");
        Interact();
        /*if (other.CompareTag("Player")){
            Debug.Log("Other=Player");
            Interact();
        }*/
    }

    void OnTriggerStay(Collider other)
    {
        Debug.Log("Player in trigger area");

    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Player leaving");
        DoNothing();
    }

    void Interact (){
        
        Debug.Log("Interact");
        var lightComponent = targetLight.GetComponent<Light>();

        if (lightComponent.enabled==false){
            lightComponent.enabled=true;
        } else {
            lightComponent.enabled=false;
        }

    }

    void DoNothing(){

        Debug.Log("DoNothing");
        var lightComponent = targetLight.GetComponent<Light>();

        if (lightComponent.enabled==false){
            lightComponent.enabled=false;
        } else {
            lightComponent.enabled=true;
        }

    }
}
