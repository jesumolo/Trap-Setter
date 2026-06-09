using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    //Component Scripts
    BasicEnemyRoam roam;
    BasicEnemyChaseV2 chase;
    LineOfSight los;

    //State controller
    public enum State { Roam, Idle, Chase };    //Idle state is only activated after the game ends (lose/win)
    public State currentState;
    bool stateComplete;

    //References needed for all states
    public float speed;
    public Transform movePoint;

    //This object's grid position
    public Vector2 currentPosCoords;

    //Player data (Chase state)
    public Vector2 playerPosCoords;

    void Start()
    {
        movePoint.parent = null;

        //Component scripts
        roam = GetComponent<BasicEnemyRoam>();
        chase = GetComponent<BasicEnemyChaseV2>();
        los = GetComponent<LineOfSight>();

        //Start state
        UpdateState(State.Roam);
    }

    private void OnEnable()
    {
        //Subscribe to events
        GameManager.Instance.OnGameStateChange += OnPlayerLose;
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
        chase.enabled = false;

        currentState = state;

        switch (state)
        {
            case State.Roam:
                roam.enabled = true;
                break;
            case State.Idle:
                los.enabled = false;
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
    }
    public void RequestChaseState()
    {
        UpdateState(State.Chase);
    }

    private void OnTriggerEnter2D(Collider2D other) //Kill player on contact / Lose game
    {
        if (other.tag == "Player")
        {
            GameManager.Instance.UpdateGameState(GameState.Lose);            
        }
    }

    private void OnPlayerLose(GameState state)
    {
        if (state == GameState.Lose)
        {
            UpdateState(State.Idle);
        }
    }
}
