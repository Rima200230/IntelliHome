using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.AI;

public class NewMonoBehaviourScript : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator animatior;

    public LightInteraction lightInteraction;
    public GameObject Player;
    public int natureCall = 0; //this is the toilet counter
    public int cleanliness = 0; //counter for showering
    public bool bathRoomOcc; //bathroom occupied
    public Transform toilet;
    public Transform shower;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animatior = GetComponent<Animator>();
        StartCoroutine(ManageCounters());// delay the call of ManageCounters()
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ManageCounters() //adds 1 to counters and resets them when full
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 5f)); //delay the within a range from

            if (natureCall != 100)
            {
                natureCall++;
                Debug.Log(natureCall);
            }
            yield return new WaitForSeconds(Random.Range(1f, 5f));//...
            if (cleanliness != 100)
            {
                cleanliness++;
                Debug.Log(cleanliness);
            }
        }

    }
    public void GoToShower() //should be called when Counter is full
    {

        if (cleanliness == 100)
        {
            if (lightInteraction.playersInRoom < 1)
            {
                agent.destination = shower.position;
                cleanliness = 0;
            }

        }

    }
    public void GoToToilette() //should be called when Counter is full
    {
        if (natureCall == 100)
        {
            if (lightInteraction.playersInRoom < 1)
            {
                agent.destination = shower.position;
                natureCall = 0;
                if (cleanliness >= 5)
                {
                    cleanliness -= 5;
                }
            }
        }

    }
}