using UnityEngine;

public class BathRoomOccupation : MonoBehaviour
{
    public bool bathRoomOcc;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bathRoomOcc = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bathRoomOcc = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bathRoomOcc = false;
        }
    }

}