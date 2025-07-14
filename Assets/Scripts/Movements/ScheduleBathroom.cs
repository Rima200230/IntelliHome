using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.AI;

public class ScheduleBathroom : MonoBehaviour
{

    public CharacterMovement characterMovement;
    public BathRoomOccupation bathRoomOccupation;
    private NavMeshAgent agent;
    private Animator animator;
    private bool usedBathroom;
    

    public LightInteraction lightInteraction;
    public GameObject Player;
    public int natureCall;  //this is the toilet counter
    public int dirtiness; //counter for showering
    public Transform toilet;
    public Transform shower;
    public Transform sink;
    public bool inBathroom;
    public bool onTheWay;





    void Start()
    {
        natureCall = 0;
        dirtiness = 0;
        onTheWay = false;
        inBathroom = false;
        usedBathroom = false;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        StartCoroutine(ManageShower());
        StartCoroutine(ManageToilet()); 
    }

    // Update is called once per frame
    void Update()
    {

        if (dirtiness >= 100 && !bathRoomOccupation.bathRoomOcc)
        {

            GoToTarget(shower);
        }
        if (natureCall >= 100 && !bathRoomOccupation.bathRoomOcc)
        {

            GoToTarget(toilet);
        }
        if (bathRoomOccupation.bathRoomOcc && !inBathroom)
        {
            if (onTheWay)
            {
                StopCharacter();
            }
        }
        if (usedBathroom == true)
        {
            StartCoroutine(WashHands());
        }
        
    }
    
    IEnumerator ManageToilet() 
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 15f)); 
            if (natureCall < 100)
            {
                natureCall++;
                Debug.Log(natureCall);
            }
        }

    }

    IEnumerator ManageShower()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 20f));
            if (dirtiness < 100)
            {
                dirtiness++;
                Debug.Log(dirtiness);
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bathroom"))
        {
            inBathroom = true;
        }
        if (other.CompareTag("Toilet"))
        {
            natureCall = 0;
            StartCoroutine(MovementIDLE());
            usedBathroom = true;
        }
        if (other.CompareTag("Shower"))
        {
            dirtiness = 0;
            StartCoroutine(MovementIDLE());
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bathroom"))
        {
            inBathroom = false;
            bathRoomOccupation.bathRoomOcc = false;
            onTheWay = false;        
        }
    }
    void GoToTarget(Transform target)
    {
        animator.SetTrigger("WakeUp");
        agent.destination = target.position;
        onTheWay = true;
    }
    void StopCharacter()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        onTheWay = false;
        StartCoroutine(MovementIDLE());
    }

    IEnumerator WashHands()
    {
        agent.destination = sink.position;
        usedBathroom = false;
        yield return new WaitForSeconds(3);
    }
    IEnumerator MovementIDLE()
    {
        yield return new WaitForSeconds(3);
        agent.ResetPath();
        characterMovement.isMoving = false;
        characterMovement.currentState = CharacterMovement.RoutineActions.IDLE;
        characterMovement.SetMovement();
    }
}

