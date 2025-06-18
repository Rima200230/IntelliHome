using UnityEngine;

public class ToiletPresence : MonoBehaviour
{
    public ToiletVentilation toiletVentilation;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            toiletVentilation?.TurnOnFan();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            toiletVentilation?.TurnOffFan();
        }
    }
}
