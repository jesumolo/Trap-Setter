using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    //Custom Component Scripts
    BasicEnemyRoam roam;
    BasicEnemyChaseV2 chase;
    LineOfSight los;

    //Other component scripts
    Animator anim;
    SpriteRenderer sr;  //Temp for flipX

    //State controller
    public enum State { Roam, Idle, Chase };    //Idle state is only activated after the game ends (lose/win)
    public State currentState;
    bool stateComplete;

    //References needed for all states
    public float speed;
    public Transform movePoint;
    public int pathPointTargetIndex;

    //This object's grid position
    public Vector2 currentPosCoords;

    //Player data (Chase state)
    public Vector2 playerPosCoords;

    void Start()
    {
        //Subscribe to events
        GameManager.Instance.OnGameStateChange += OnPlayerLose;

        movePoint.parent = null;

        //Component scripts
        roam = GetComponent<BasicEnemyRoam>();
        chase = GetComponent<BasicEnemyChaseV2>();
        los = GetComponent<LineOfSight>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();    //Temp for flipX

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

        //Always move towards move point
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);

        //Animation
        Animate();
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

    public void FollowPath(List<Vector2?> path)
    {

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            if (path != null)
            {
                Vector2 mpCoords = LevelSetup.grid.GetWorldPos((int)path[pathPointTargetIndex].Value.x, (int)path[pathPointTargetIndex].Value.y);
                movePoint.position = new Vector2(mpCoords.x + LevelSetup.grid.cellSize / 2, mpCoords.y + LevelSetup.grid.cellSize / 2);

                if (pathPointTargetIndex < path.Count - 1)
                {
                    pathPointTargetIndex++;

                }
            }
            else
            {
                //Debug.Log("No path found.");
                //This means the goal node is unreachable. Here the enemy would need to find a new goal node.
            }

        }
    }

    private void Animate()
    {
        //All sr.flipX lines are temporary for the placeholder sprites
        switch(los.facingDir)
        {
            case (Direction.Up):
                anim.SetFloat("x", 0);
                anim.SetFloat ("y", 1);
                sr.flipX = false;
                break;
            case (Direction.Down):
                anim.SetFloat("x", 0);
                anim.SetFloat("y", -1);
                sr.flipX = false;
                break;
            case (Direction.Left):
                anim.SetFloat("x", -1);
                anim.SetFloat("y", 0);
                sr.flipX = true;
                break;
            case (Direction.Right):
                anim.SetFloat("x", 1);
                anim.SetFloat("y", 0);
                sr.flipX = false;
                break;
        }
    }
}
