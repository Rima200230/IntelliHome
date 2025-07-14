using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR.Haptics;
public class CharacterMovement : MonoBehaviour
{
    public Transform playerTransformParent;
    private Transform[] playerTransforms;
    NavMeshAgent agent;
    Animator animatior;
    public float zValue;
    public float xValue;
    public Vector3 xzVector;
    public bool isMoving = false;
    private float nextMoveTime = 0f;
    public float moveInterval = 3f; // wie oft ein neues Ziel gesetzt wird (in Sekunden)
    public RoutineActions currentState;
    public ScheduleSleep scheduleSleep;
    public Coroutine movementCoroutine;

    public enum RoutineActions
    {
        SLEEP,
        EAT,
        IDLE
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animatior = GetComponent<Animator>();
        currentState = RoutineActions.IDLE;

        // Array initialisieren
        playerTransforms = new Transform[14]; //we should change this, rework on the characters moving to objects. 
        for (int i = 0; i < 14; i++)
        {
            playerTransforms[i] = playerTransformParent.GetChild(i);
        }
    }
    //Update wiederholt sich jedes Frame
    void Update()
    {
        SetMovement();
    }
    //Delay fuer Methoden hinzugefuegt
    public IEnumerator MoveToVector()
    {
        yield return new WaitForSeconds(3);
        float xValue = Random.Range(-10f, 10f);
        float zValue = Random.Range(-10f, 10f);
        Vector3 xzVector = new Vector3(xValue, 0, zValue);
        agent.destination = xzVector;

        // warte bis der Charakter die Aktion beendet hat
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance || agent.velocity.sqrMagnitude > 0.1f)
        {
            yield return null;
        }
        yield return new WaitForSeconds(3);
        isMoving = false;
    }
    public IEnumerator MoveToRandomTarget()
    {
        int randomIndex = Random.Range(0, playerTransforms.Length);
        agent.destination = playerTransforms[randomIndex].position;

        // warte bis der Charakter die Aktion beendet hat
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }
        // warte 3 Sekunden
        yield return new WaitForSeconds(3);
        isMoving = false;
    }
    public void SetMovement()
    {
        if (!isMoving && Time.time >= nextMoveTime && currentState == RoutineActions.IDLE)
        {
            isMoving = true;

            if (Random.value < 0.5f)
                movementCoroutine = StartCoroutine(MoveToRandomTarget());
            else
                movementCoroutine = StartCoroutine(MoveToVector());
            //verhindert, Update sich sehr schnell wiederholt
            nextMoveTime = Time.time + moveInterval;
        }

        animatior.SetFloat("Speed", agent.velocity.magnitude);
    }
    
}