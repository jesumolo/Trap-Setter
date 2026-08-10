using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BasicEnemy : MonoBehaviour
{
    //Custom Component Scripts
    BasicEnemyRoam roam;
    BasicEnemyChaseV2 chase;
    LineOfSight los;

    //Other component scripts
    Animator anim;
    SpriteRenderer sr;  //Temp for flipX
    [SerializeField] GameObject wsc;    //World Space Canvas

    //State controller
    public enum State { Roam, Idle, Chase };
    public State currentState;
    bool stateComplete;

    //References needed for all states
    public float speed;
    private float roamSpeed = 7, chaseSpeed = 9, searchSpeed = 5;
    private bool searching;
    public Transform movePoint;
    public int pathPointTargetIndex;

    //This object's grid position
    public Vector2 currentPosCoords;

    //Player data (Chase state)
    public Vector2 playerPosCoords;

    //UI
    [SerializeField] Image[] emotes = new Image[2];
    public bool chasingEmote, lostEmote, showEmote;

    //For roam state
    public int firstRoamTargetIndex = 1;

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

        //Manage enemy speed based on state
        ChangeSpeed();

        //Always move towards move point
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);

        //If an enemy passes over a cell that is being built on by the player, turn towards player to begin chasing
        if (PlaceTrap.building)
        {
            if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f && Vector3.Distance(currentPosCoords, PlaceTrap.buildingOnCell) <= 0.5f)
            {
                UpdateState(State.Idle);    //Update to idle state just so no other scripts try to override moving the move point.
                movePoint.transform.position = PlayerMovement.player.transform.position;
                RequestChaseState();
            }
        }

        //Animation
        Animate();

        //Manage emotes
        if (showEmote)
        {
            if (!wsc.activeSelf)
                wsc.SetActive(true);

            DisplayEmote();
        }
        else
        {
            if (wsc.activeSelf)
                wsc.SetActive(false);
        }
    }

    //This function handles state changes, and which scripts should be active based on the respective state.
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

    //Transition to roam/patrol state.
    public void RequestRoamState()
    {
        #region Find nearest cell in the roam path

        LevelSetup.grid.GetCoords(transform.position, out int x, out int y);

        Vector2 posCoords = new Vector2(x, y);
        float currentPtDist;
        float smallestDist = float.MaxValue;
        int closestPtIndex = -1;

        foreach (Vector2 pathPoint in roam.roamPathPoints)
        {
            currentPtDist = Vector3.Distance(posCoords, pathPoint);

            if (currentPtDist < smallestDist)
            {
                smallestDist = currentPtDist;
                closestPtIndex = roam.roamPathPoints.IndexOf(pathPoint);
            }               
        }

        if (closestPtIndex > -1)
        {
            firstRoamTargetIndex = closestPtIndex;
        }

        //When the enemy returns to the roam state, they will return to their nearest cell in the roam path.
        //This makes their recovery feel a lot more natural, and emulates a pseudo "search" state between chase and roam states.

        #endregion

        UpdateState(State.Roam);
    }

    //Transition to chase state.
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

    public void DisplayEmote()
    {
        if (chase.turnPoints.Count() > 0 || los.canSeePlayer)
        {
            searching = false;

            if (!emotes[0].enabled)
            {
                emotes[1].enabled = false;  //Disable question emote
                emotes[0].enabled = true;   //Enable exclam emote
            }
        }
        else
        {
            searching = true;

            if (!emotes[1].enabled)
            {
                emotes[0].enabled = false;  //Disable exclam emote
                emotes[1].enabled = true;   //Enable question emote
            }
        }
    }

    public void ShowHideEmote(bool value)
    {
        showEmote = value;

        if (!value)
            searching = false;
    }

    private void ChangeSpeed()
    {
        if (searching)
        {
            speed = searchSpeed;
        } 
        else if (currentState == State.Chase)
        {
            speed = chaseSpeed;
        }
        else
        {
            speed = roamSpeed;
        }
    }
}
