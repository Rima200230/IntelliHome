using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR.Haptics;
public class ScheduleSleep : MonoBehaviour
{
    public CharacterMovement characterMovement;
    public LightInteraction lightInteraction;
    public TimeManager timeManager;
    public Transform bed;
    public GameObject player;
    public bool isSleeping;
    public int currentHour;
    NavMeshAgent agent;
    Animator animator;

    private bool hasRotated = false;
    private int sleepStart;
    private int sleepEnd;
    private int sleepDuration;
    
    private int lastDay = 0;



    private SleepLogger logger;
    private System.DateTime sleepStartTime;
    private System.DateTime sleepEndTime;
    private string playerSleepLocation;
    

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        logger = FindObjectOfType<SleepLogger>();
        
    }

    void Update()
    {
        currentHour = timeManager.gameTime.Hour;

        if (timeManager.gameTime.Day != lastDay)
        {
            lastDay = timeManager.gameTime.Day;
            SetRandomSchedule();
        }

        if (currentHour >= sleepStart && currentHour < sleepStart + 1 && !isSleeping)
        {
            sleepStartTime = timeManager.gameTime;
            characterMovement.StopCoroutine(characterMovement.movementCoroutine);
            agent.ResetPath();
            GoToBed();
        }

        else if (currentHour == sleepEnd && isSleeping)
        {
            sleepEndTime = timeManager.gameTime;
            characterMovement.currentState = CharacterMovement.RoutineActions.IDLE;
            isSleeping = false;
            hasRotated = false;
            animator.SetTrigger("WakeUp");
            if (logger != null)
            {
                logger.LogSleep(player.name, sleepStartTime, sleepEndTime, sleepDuration, playerSleepLocation);
            }
            Debug.Log($"{player.name} woke up at {sleepEnd}.");
        }
        
    }
    public void GoToBed()
    {
        characterMovement.currentState = CharacterMovement.RoutineActions.SLEEP;
        playerSleepLocation = bed.name;
        agent.SetDestination(bed.position);
        float distanceToBed = Vector3.Distance(player.transform.position, bed.position);
        if (distanceToBed < .7f) StartCoroutine(Sleep());
    }
    public IEnumerator Sleep()
    {
        isSleeping = true;
        characterMovement.isMoving = false;

        yield return new WaitForSeconds(3);
        if (!hasRotated)
        {
            player.transform.rotation = Quaternion.Euler(290, 0, 0);
            hasRotated = true;
        }
        
        animator.SetTrigger("SleepTrigger");
    }


    public void SetRandomSchedule()
    {
        sleepStart = Random.Range(0, 2);

        sleepDuration = Random.Range(5, 8);

        sleepEnd = sleepStart + sleepDuration;

        Debug.Log($"{player.name} sleeps at {sleepStart}, wakes up {sleepEnd}, duration: {sleepDuration} hours.");
    }

    
}