using UnityEngine;

public class ToiletTrigger : MonoBehaviour
{
     // Reference to the connected ToiletManager
    public ToiletManager toiletManager;

    // Timestamp of the last flush (initialized far in the past)
    private float lastFlushTime = -Mathf.Infinity;

    // Cooldown time in seconds to avoid repeated flushes
    public float flushCooldown = 3f;

    // Called when another collider enters the trigger zone
    private void OnTriggerEnter(Collider other)
    {
        // List of player names allowed to trigger the toilet
        string[] allowedPlayers = { "Tim", "Tina", "Tim Jr." };

        // Check if the entering object is an allowed player and cooldown has passed
        foreach (string playerName in allowedPlayers)
        {
            if (other.gameObject.name == playerName && Time.time - lastFlushTime >= flushCooldown)
            {
                lastFlushTime = Time.time;                      // Update last flush time
                toiletManager.TryFlushFromPlayer(playerName);   // Trigger flush via ToiletManager
                break;                                          // Exit loop once matched
            }
        }
    }
}