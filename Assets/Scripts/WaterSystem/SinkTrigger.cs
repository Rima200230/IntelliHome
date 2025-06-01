using UnityEngine;

public class SinkTrigger : MonoBehaviour
{
    // Reference to the SinkManager that handles water usage logic
    public SinkManager sinkManager;

    // Called when another collider enters the trigger zone
    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the player and the sink is not already in use
        if (other.CompareTag("Player") && !sinkManager.IsPlayerInZone())
        {
            // Start the sink, passing the player's name for logging
            sinkManager.StartSink(other.name);
        }
    }

    // Called when another collider exits the trigger zone
    private void OnTriggerExit(Collider other)
    {
        // Check if the collider belongs to the player
        if (other.CompareTag("Player"))
        {
            // Notify the SinkManager that the player left the area
            sinkManager.OnPlayerExit();
        }
    }
}