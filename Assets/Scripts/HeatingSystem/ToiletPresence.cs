using UnityEngine;

public class ToiletPresence : MonoBehaviour
{
    // Reference to the ventilation controller for the toilet
    public ToiletVentilation toiletVentilation;

    // Called when a collider enters the trigger zone (e.g., a player enters the toilet)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            toiletVentilation?.TurnOnFan();
        }
    }

    // Called when a collider exits the trigger zone (e.g., the player leaves the toilet)
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            toiletVentilation?.TurnOffFan();
        }
    }
}
