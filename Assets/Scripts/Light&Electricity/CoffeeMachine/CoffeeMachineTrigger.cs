using UnityEngine;

public class CoffeeMachineTrigger : MonoBehaviour
{
    public CoffeeMachineManager coffeeMachineManager;
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        if (coffeeMachineManager != null)
        {
            coffeeMachineManager.TryStartBrew(other.name);
        }
        else
        {
            Debug.LogError("[CoffeeMachineTrigger] coffeeMachineManager is not assigned in the Inspector!");
        }
    }
}
}
