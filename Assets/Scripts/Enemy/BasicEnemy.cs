using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
//using UnityEngine.UIElements;

public class BasicEnemy : MonoBehaviour
{
    //Custom Component Scripts
    BasicEnemyWander wander;
    BasicEnemyChaseV3 chase;
    BasicEnemySearch search;
    LineOfSight los;

    //Other component scripts
    Animator anim;
    SpriteRenderer sr;  //Temp for flipX
    [SerializeField] GameObject wsc;    //World Space Canvas

    //State controller
    public enum State { Wander, Chase, Search, Idle, Roam}; //Roam is just temporary
    public State currentState;
    //bool stateComplete;

    //References needed for all states
    public float speed;
    [SerializeField] private float roamSpeed = 5, chaseSpeed = 20, searchSpeed = 5;
    private bool searching;
    public Transform movePoint;
    public IntentionTiles it;
    [SerializeField] public LinkedList<Vector2> fullPath = new();
    [SerializeField] LayerMask walls;

    //This object's grid position
    public Vector2 currentPosCoords;

    //Move point's grid position
    private Vector2 movePointCoords;

    //Player data (Chase state)
    public Vector2 playerPosCoords;

    //UI
    [SerializeField] Image[] emotes = new Image[2];
    public bool chasingEmote, lostEmote, showEmote;

    void Start()
    {
        //Subscribe to events
        GameManager.Instance.OnGameStateChange += OnPlayerLose;

        it = movePoint.GetChild(0).GetComponent<IntentionTiles>();
        movePoint.parent = null;

        //Component scripts
        wander = GetComponent<BasicEnemyWander>();
        chase = GetComponent<BasicEnemyChaseV3>();
        search = GetComponent<BasicEnemySearch>();
        los = GetComponent<LineOfSight>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();    //Temp for flipX

        //Start state
        UpdateState(State.Wander);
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

        //Move point grid position'
        LevelSetup.grid.GetCoords(transform.position, out int mpCoordsX, out int mpCoordsY);
        movePointCoords = new Vector2(mpCoordsX, mpCoordsY);

        //Player's grid position
        if (currentState == State.Chase)
        {
            LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerPosX, out int playerPosY);
            playerPosCoords = new Vector2(playerPosX, playerPosY);
        }

        //Check if path needs to be extended
        //We extend it when it hits 5 or less because the intention tiles always want to display 5 cells at a time.
        if (currentState == State.Wander)
        {
            while (fullPath.Count <= 5)
            {
                if (fullPath.Count > 0)
                {
                    if (!ExtendPath(fullPath.Last.Value))
                    {
                        Debug.LogWarning("Path not extended! Exiting loop.");
                        break;  //This is what happens when the path is not able to be extended
                                //Temporarily we will just break the loop
                    }
                }
                else
                {
                    if (!ExtendPath(currentPosCoords))
                    {
                        Debug.LogWarning("Path not extended! Exiting loop.");
                        break;  //This is what happens when the path is not able to be extended
                                //Temporarily we will just break the loop
                    }
                }

                String fpTxt = "";
                LinkedListNode<Vector2> currentPathNode = fullPath.First;

                while (currentPathNode != null)
                {
                    Vector2 cpnVal = currentPathNode.Value;
                    fpTxt += cpnVal.ToString() + " -> ";
                    currentPathNode = currentPathNode.Next;
                }

                Debug.Log("Path extended.");
                Debug.Log("New Full Path: " + fpTxt);
            }
        }

        if (currentState == State.Chase && fullPath.Count <= 0)
        {
            ExtendPath(currentPosCoords);
        }

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            AdvancePath(fullPath);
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
        DisplayEmote();

        if (showEmote)
        {
            if (!wsc.activeSelf)
                wsc.SetActive(true);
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
        wander.enabled = false;
        chase.enabled = false;
        search.enabled = false;

        currentState = state;

        switch (state)
        {
            case State.Wander:
                wander.enabled = true;
                break;
            case State.Search:
                //search.enabled = true;
                break;
            case State.Chase:
                chase.enabled = true;
                break;
            case State.Idle:
                los.enabled = false;
                break;
            default:
                break;
        }
    }

    //Old
    public void RequestRoamState()
    {

    }

    //Transition to wander state.
    public void RequestWanderState()
    {
        fullPath.Clear();

        UpdateState(State.Wander);
    }

    //Transition to chase state.
    public void RequestChaseState()
    {
        fullPath.Clear();

        UpdateState(State.Chase);
    }

    //Transition to search state.
    public void RequestSearchState()
    {
        UpdateState(State.Search);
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

    public bool ExtendPath(Vector2 origin)
    {
        switch (currentState)
        {
            case (State.Wander):
                //Call PathExtension by passing in the end of the current path as the origin
                //Also need to get the previous cell of fullPath to determine the direction the enemy
                //will be facing

                Vector2 prevCell;

                if (fullPath.Count > 1)
                    prevCell = fullPath.Last.Previous.Value;
                else
                    prevCell = currentPosCoords + new Vector2(0, 1);    //Facing down by default

                Vector2 dirVector = origin - prevCell;

                List<Vector2> subpath = wander.PathExtension(origin, dirVector);

                if (subpath == null || subpath.Count == 0)
                {
                    return false;   //Temporary? Returns false if path cannot be extended
                }                   

                foreach (Vector2 c in subpath)
                {
                    /*if (c == subpath[0] && c == origin)
                    {
                        continue;
                    }*/

                    fullPath.AddLast(c);
                }

                return true;

            case (State.Chase):

                Vector2 dir = playerPosCoords - currentPosCoords;
                dir.Normalize();

                List<Vector2> sp = chase.PathExtension(currentPosCoords, dir);

                if (sp == null || sp.Count == 0)
                {
                    return false;   //Temporary? Returns false if path cannot be extended
                }

                foreach (Vector2 c in sp)
                {
                    fullPath.AddLast(c);
                }

                return true;

            case (State.Search):

            default:
                return false;   //Temp
        }
    }

    public void AdvancePath(LinkedList<Vector2> path)
    {
        if (path != null)
        {
            //Pop head of path when it is reached
            if (Vector3.Distance(movePointCoords, fullPath.First()) <= 0.05f)
            {
                path.RemoveFirst();
            }            

            Vector2 mpCoords = LevelSetup.grid.GetWorldPos((int)path.First.Value.x, (int)path.First.Value.y);
            Vector2 mpNextPos = new Vector2(mpCoords.x + LevelSetup.grid.cellSize / 2, mpCoords.y + LevelSetup.grid.cellSize / 2);

            if (!Physics2D.OverlapCircle(mpNextPos, 0.2f, walls))
            {
                movePoint.position = mpNextPos;
            }
            else
            {
                if (currentState == State.Wander)
                    fullPath.Clear();

                if (currentState == State.Chase)
                    RequestWanderState();
            }
                                               
            it.UpdateTiles(path);

            if (Physics2D.OverlapCircle(movePoint.position, 0.2f, walls))
            {
                Debug.Log("Bumped into wall");
                fullPath.Clear();
            }
        }
        else
        {
            //Debug.Log("No path found.");
            //This means the goal node is unreachable. Here the enemy would need to find a new goal node.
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
        if (currentState == State.Chase)
        {
            showEmote = true;

            if (!emotes[0].enabled)
            {
                emotes[1].enabled = false;  //Disable question emote
                emotes[0].enabled = true;   //Enable exclam emote
            }
        }
        else if (currentState == State.Search)
        {
            showEmote = true;

            if (!emotes[1].enabled)
            {
                emotes[0].enabled = false;  //Disable exclam emote
                emotes[1].enabled = true;   //Enable question emote
            }
        }
        else
        {
            if (showEmote)
                showEmote = false;
        }
    }

    public void ShowHideEmote(bool value)
    {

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
