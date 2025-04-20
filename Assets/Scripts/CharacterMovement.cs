using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class CharacterMovement : MonoBehaviour
{
   /* public Transform playerTransform1;
    public Transform playerTransform2;
    public Transform playerTransform3;
    */
    public Transform playerTransformParent; 
    private Transform[] playerTransforms;
    NavMeshAgent agent;
    Animator animatior;
    public float zValue;
    public float xValue;
    public Vector3 xzVector;
    private float nextMoveTime = 0f;
    public float moveInterval = 5f; // wie oft ein neues Ziel gesetzt wird (in Sekunden)
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();    
        animatior = GetComponent<Animator>();
        // Array initialisieren

        playerTransforms = new Transform[6];
        
        for (int i = 0; i < 6; i++)
        {
            playerTransforms[i] = playerTransformParent.GetChild(i);
        }
       // MoveToRandomTarget();
    }

    // Update is called once per frame
    /*void Update()
    {
        agent.destination = playerTransform.position;
        animatior.SetFloat("Speed",agent.velocity.magnitude);
    }*/
    void Update()
    {
        // Setzt alle paar Sekunden ein neues zufälliges Ziel
        
        if (Time.time >= nextMoveTime)
        {
            if (Random.value < 0.5f){
            
            MoveToRandomTarget();
            nextMoveTime = Time.time + moveInterval;

            } else {
        
            float xValue = Random.Range(-5f, 5f);
            float zValue = Random.Range(-5f, 5f);
            Vector3 xzVector = new Vector3(xValue, 0, zValue);

            agent.destination = xzVector;

            nextMoveTime = Time.time + moveInterval;
            }
        }

        // Animationsgeschwindigkeit setzen
        animatior.SetFloat("Speed", agent.velocity.magnitude);
    }

     void MoveToRandomTarget()
    {
        int randomIndex = Random.Range(0, playerTransforms.Length);
        agent.destination = playerTransforms[randomIndex].position;
    }
    

}