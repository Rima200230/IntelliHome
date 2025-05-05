using UnityEngine;

public class ToiletTrigger : MonoBehaviour
{
    public ToiletManager toiletManager;
    private float lastFlushTime = -Mathf.Infinity;
    public float flushCooldown = 3f;

    private void OnTriggerEnter(Collider other)
    {
        string[] allowedPlayers = { "Tim", "Tina", "Tim Jr." };
        foreach (string playerName in allowedPlayers)
        {
            if (other.gameObject.name == playerName && Time.time - lastFlushTime >= flushCooldown)
            {
                lastFlushTime = Time.time;
                toiletManager.TryFlushFromPlayer(playerName);
                break;
            }
        }
    }
}