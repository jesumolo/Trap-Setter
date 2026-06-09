using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    //State Scripts
    BasicEnemyRoam roam;
    //BasicEnemyRecoverToPath rtp;
    BasicEnemyChaseV2 chase;
    LineOfSight los;

    //State controller
    public enum State { Roam, Idle, Chase };
    public State currentState;
    bool stateComplete;

    //References needed for all states
    //public DjikstrasPathfinding pf;
    public float speed;
    public Transform movePoint;


    //Object's grid position
    public Vector2 currentPosCoords;

    //Player data (Chase state)
    public Vector2 playerPosCoords;

    void Start()
    {
        //Subscribe to events
        GameManager.Instance.OnGameStateChange += OnPlayerLose;

        //pf = GetComponent<DjikstrasPathfinding>();
        movePoint.parent = null;

        //State scripts
        roam = GetComponent<BasicEnemyRoam>();
        chase = GetComponent<BasicEnemyChaseV2>();
        los = GetComponent<LineOfSight>();

        //Start state
        UpdateState(State.Roam);
    }

    private void OnDestroy()
    {
        //Unsubscribe from events
        GameManager.Instance.OnGameStateChange -= OnPlayerLose;
    }

    private void Update()
    {
        //This object's grid position
        LevelSetup.grid.GetCoords(transform.position, out int currentPosX, out int currentPosY);
        currentPosCoords = new Vector2(currentPosX, currentPosY);

        //Player's grid position
        if (currentState == State.Chase)
        {
            LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerPosX, out int playerPosY);
            playerPosCoords = new Vector2(playerPosX, playerPosY);
        }

        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);
    }

    void UpdateState(State state)
    {
        roam.enabled = false;
        //rtp.enabled = false;
        chase.enabled = false;

        currentState = state;

        switch (state)
        {
            case State.Roam:
                roam.enabled = true;
                break;
            case State.Idle:
                los.enabled = false;
                //UpdateIdle();
                break;
            case State.Chase:
                chase.enabled = true;
                break;
            default:
                break;
        }
    }

    public void RequestRoamState()
    {
        UpdateState(State.Roam);
        //Debug.Log("State changed to roam.");
    }
    public void RequestChaseState()
    {
        UpdateState(State.Chase);
        //Debug.Log("State changed to chase.");
    }

    private void OnTriggerEnter2D(Collider2D other) //Kill player on contact / Lose game
    {
        if (other.tag == "Player")
        {
            //Destroy(other.gameObject);
            GameManager.Instance.UpdateGameState(GameState.Lose);            
        }
    }

    private void OnPlayerLose(GameState state)
    {
        if (state == GameState.Lose)
        {
            UpdateState(State.Idle);
            //Debug.Log("State changed to idle.");
        }
    }

    void SelectState()  //This is for when the enemy sees a trap or sees the player and changes states. This function determines which state it changes to.
    {

    }
}
