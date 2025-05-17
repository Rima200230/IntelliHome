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

    public Transform rightSide_bed;
    public Transform leftSide_bed;
    public Transform couch;
    public GameObject player;
    NavMeshAgent agent;
    Animator animatior;
    

    private float sleepStart;
    private float sleepEnd;
    private float sleepDuration;
    public float currentHour;
    private bool isSleeping;
    private int lastDay = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animatior = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        currentHour = lightInteraction.currentHour;

        //Set a random sleep schedule every day
        if (timeManager.gameTime.Day != lastDay)
        {
            lastDay = timeManager.gameTime.Day;
            SetRandomSchedule();
        }

        //Check if it is time to sleep
        if (currentHour == sleepStart && !isSleeping)
        {
            GoToSleep();
        }
        //Check if it is time to wake up
        else if (currentHour == sleepEnd && isSleeping)
        {
            characterMovement.currentState = CharacterMovement.RoutineActions.IDLE;
            isSleeping = false;
            Debug.Log($"{player.name} woke up at {currentHour:F2}.");
        }
    }

    //Directs the playes where to sleep
    public void GoToSleep()
    {
        characterMovement.currentState = CharacterMovement.RoutineActions.SLEEP;
        isSleeping = true;
        if (player.name == "Tim") agent.destination = rightSide_bed.position;
        if (player.name == "Tina") agent.destination = leftSide_bed.position;
        if (player.name == "Tim Jr.") agent.destination = couch.position;

        animatior.SetFloat("Speed", agent.velocity.magnitude);
        Debug.Log($"{player.name} is going to sleep at {currentHour}.");

    }

    //Set random times for when the player goes to sleep, wakes up and how long they sleep
    public void SetRandomSchedule()
    {

        sleepStart = Random.Range(24, 26);
        if (sleepStart >= 24) sleepStart -= 24;

        sleepDuration = Random.Range(5, 10);

        sleepEnd = sleepStart + sleepDuration;
        if (sleepEnd >= 24) sleepEnd -= 24;

        Debug.Log($"{player.name} sleeps at {sleepStart:F2}, wakes up {sleepEnd:F2}, duration: {sleepDuration:F2} hours.");
    }


}
