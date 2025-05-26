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
    NavMeshAgent agent;
    Animator animator;


    private int sleepStart;
    private int sleepEnd;
    private int sleepDuration;
    public int currentHour;
    private bool isSleeping;
    private int lastDay = 0;


    private SleepLogger logger;
    private System.DateTime sleepStartTime;
    private System.DateTime sleepEndTime;
    //private System.TimeSpan sleepDurationTime;
    private string playerSleepLocation;
    public Coroutine sleepingCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); //allows the player to move using Unity's pathfinding system
        animator = GetComponent<Animator>();
        logger = FindObjectOfType<SleepLogger>();
    }

    // Update is called once per frame
    void Update()
    {
        currentHour = timeManager.gameTime.Hour;

        //Set a random sleep schedule every day
        if (timeManager.gameTime.Day != lastDay)
        {
            lastDay = timeManager.gameTime.Day;
            SetRandomSchedule();
        }

        //Check if it is time to sleep
        if (currentHour >= sleepStart && currentHour < sleepStart + 1 && !isSleeping)  
        {
            sleepStartTime = timeManager.gameTime;
            characterMovement.StopCoroutine(characterMovement.movementCoroutine);
            agent.ResetPath();

            sleepingCoroutine = StartCoroutine(GoToSleep());
            //Debug.Log($"{player.name} is going to sleep at {sleepStart}.");
        }
        //Check if it is time to wake up
        else if (currentHour == sleepEnd && isSleeping)
        {
            sleepEndTime = timeManager.gameTime;
            characterMovement.currentState = CharacterMovement.RoutineActions.IDLE;
            StopCoroutine(sleepingCoroutine);
            isSleeping = false;
            //sleepDurationTime = sleepEndTime - sleepStartTime;

            if (logger != null)
            {
                logger.LogSleep(player.name, sleepStartTime, sleepEndTime, sleepDuration, playerSleepLocation);
            }

            Debug.Log($"{player.name} woke up at {sleepEnd}.");
        }
    }


    //Directs the playes where to sleep
    public IEnumerator GoToSleep()
    {
        
        characterMovement.currentState = CharacterMovement.RoutineActions.SLEEP;

        agent.destination = bed.position;
        playerSleepLocation = bed.name;

        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }
        yield return new WaitForSeconds(3);
        
        isSleeping = true;
        characterMovement.isMoving = false;
    }

    //Set random times for when the player goes to sleep, wakes up and how long they sleep
    public void SetRandomSchedule()
    {
        sleepStart = Random.Range(0, 2);

        sleepDuration = Random.Range(5, 10);
        
        sleepEnd = sleepStart + sleepDuration;

        Debug.Log($"{player.name} sleeps at {sleepStart}, wakes up {sleepEnd}, duration: {sleepDuration} hours.");
    }

}