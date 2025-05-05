using UnityEngine;

public class SinkTrigger : MonoBehaviour
{
    public SinkManager sinkManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sinkManager.StartSink(other.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sinkManager.OnPlayerExit();
        }
    }
}