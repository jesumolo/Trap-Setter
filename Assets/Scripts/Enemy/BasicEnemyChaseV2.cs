using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.UI;

public class BasicEnemyChaseV2 : MonoBehaviour
{
    [SerializeField] BasicEnemy brain;

    float speed;
    Transform movePoint;
    LineOfSight los;

    public Deque<TurnPoint> turnPoints = new Deque<TurnPoint>();
    bool recordingTurnPoints;
    [SerializeField] float stopTrackingDistance;
    //private List<Vector2> pointsVisited = new();
    List<Vector2?> pttp;
    Vector2 tp;
    //float stillTimer = 0;
    [SerializeField] bool returnToPath;
    [SerializeField] float stopTrackingTime;

    //Alertness manager
    /*[SerializeField] bool alert;
    bool startSearchTimer;
    [SerializeField] float searchTime;
    [SerializeField] float searchTimer;*/

    [SerializeField] LayerMask walls;

    //UI
    [SerializeField] Image[] emotes = new Image[2];

    private void StoreTurnPoint()
    {

        if (los.canSeePlayer)
        {
            Debug.Log("Entered saw player statement");
            recordingTurnPoints = true;
        }
        else if (Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) >= stopTrackingDistance) // && los.lostSightTimer > stopTrackingTime)
        {
            if (Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) >= 5f)
            {
                Debug.Log("Player is more than 5 away from enemy");
                recordingTurnPoints = false;
            }
            else if (los.lostSightTimer > stopTrackingTime)
            {
                Debug.Log("Player beat lostSightTimer");
                recordingTurnPoints = false;
            }
        }
        else
        {
            Debug.Log("Distance from " + gameObject.name + " to player: " + Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) + ". Lost Sight Timer: " + los.lostSightTimer + "Recording path: " + recordingTurnPoints.ToString());
        }

        //Debug.Log("Distance from " + gameObject.name + " to player: " + Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) + ". Lost Sight Timer: " + los.lostSightTimer + "Recording path: " + recordingTurnPoints.ToString());

        if (recordingTurnPoints) //If the enemy can see the player, or player has been out of sight for less than a second.
        {
            if (brain.playerPosCoords.y == brain.currentPosCoords.y)    //If the player is directly in front of the enemy, check:
            {
                switch (los.facingDir)  //If player turns in direction towards enemy facing direction, do not add to queue
                {
                    case (Direction.Up):
                        if (PlayerMovement.player.GetComponent<PlayerMovement>().currentDir == Direction.Down)
                        {
                            return;
                        }
                        break;
                    case (Direction.Down):
                        if (PlayerMovement.player.GetComponent<PlayerMovement>().currentDir == Direction.Up)
                        {
                            return;
                        }
                        break;
                    case (Direction.Left):
                        if (PlayerMovement.player.GetComponent<PlayerMovement>().currentDir == Direction.Right)
                        {
                            return;
                        }
                        break;
                    case (Direction.Right):
                        if (PlayerMovement.player.GetComponent<PlayerMovement>().currentDir == Direction.Left)
                        {
                            return;
                        }
                        break;
                }
            }

            if (turnPoints.Count() > 0)
            {
                if (brain.playerPosCoords.y == brain.currentPosCoords.y || brain.playerPosCoords.x == brain.currentPosCoords.x)
                {
                    Debug.Log("Entered this block");
                    Debug.Log("Current dist to player: " + Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords));
                    Debug.Log("Current dist to peekBack: " + Vector3.Distance(brain.currentPosCoords, turnPoints.PeekBack().posCoords));

                    if (Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) < Vector3.Distance(brain.currentPosCoords, turnPoints.PeekBack().posCoords))
                    {
                        Debug.Log("Entered second block");
                        turnPoints.PopBack();
                        //turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                    }

                }

                //If player turns in more than one direction in the same position, only store the most recent direction for that position in the queue
                if (Vector3.Distance(brain.playerPosCoords, turnPoints.PeekBack().posCoords) <= 0.5f)
                {
                    turnPoints.PopBack();
                    
                    //Debug.Log("Player position: " + PlayerMovement.player.transform.position.ToString());
                }
                else
                {

                    //Enemy records where player turned.
                    turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                    //Debug
                    LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
                    Debug.Log("Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count().ToString() + ")");
                    //Debug.Log("Player position: " + PlayerMovement.player.transform.position.ToString());
                }

            }
            else
            {

                //Enemy records where player turned.
                turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                //Debug
                LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
                Debug.Log("Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count().ToString() + ")");
            }
        }
    }

    private void ReturnToPath()
    {
        if (turnPoints.Count() > 0)
        {
            PathToTurnPoint();

            if (pttp.Count > 0)
            {
                returnToPath = true;
                //Debug
                Debug.Log("Returning to path (teleport event)... Path to next turn point: ");
                foreach (Vector2? c in pttp)
                {
                    Debug.Log(c.ToString());
                }
            }
            else
            {
                returnToPath = false;
                turnPoints.PopFront();
                //Debug
                Debug.Log("Invalid path created (teleport event)... Removing turn point from queue");
            }
        } else
        {
            brain.RequestRoamState();
        }        
    }

    private void Start()
    {
        //Subscribe to events
        EventBus.Subscribe(EventType.PlayerChangeDir, StoreTurnPoint);
        EventBus.Subscribe(EventType.EnemyUseTeleport, ReturnToPath);
    }

    private void OnEnable()
    {
        speed = brain.speed;
        movePoint = brain.movePoint;
        los = brain.GetComponent<LineOfSight>();

        //UI
        if (!brain.showEmote)
        {
            brain.ShowHideEmote(true);
        }

        //Add player's initial position to turn points queue
        //alert = true;
        recordingTurnPoints = true;
        returnToPath = false;
        turnPoints.Clear();
        turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
        //Debug
        LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
        Debug.Log("PLAYER SPOTTED. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count().ToString() + ")");
        //Debug.Log("Player position: " + PlayerMovement.player.transform.position.ToString());

        //As soon as the enemy sees the player, I want to start recording every single cell they visit. If they pass the cell of the turnPoint they are supposed to turn at, immediately call return to turn point so that the enemy can continue the chase.
        //pointsVisited.Add(brain.currentPosCoords);
    }

    private void OnDestroy()
    {
        //Unsubscribe from events
        EventBus.Unsubscribe(EventType.PlayerChangeDir, StoreTurnPoint);
        EventBus.Unsubscribe(EventType.EnemyUseTeleport, ReturnToPath);
    }

    private void Update()
    {
        //FIX: Enemy sometimes skips over turn point, he will eventually find his way back, but this delays the chase significantly.
        if (returnToPath && Vector3.Distance(brain.currentPosCoords, tp) <= 0.05f)
        {
            if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
            {
                if (Vector3.Distance(tp, turnPoints.PeekFront().posCoords) <= 0.05f)
                {

                    switch (turnPoints.PeekFront().turnDir)
                    {
                        case (Direction.Up):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, 2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (rtp statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (rtp statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (rtp statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (rtp statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (rtp statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (rtp statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (rtp statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (rtp statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        default:
                            turnPoints.PopFront();
                            //Debug
                            break;
                    }

                    returnToPath = false;
                }
                else
                {
                    turnPoints.PopFront();
                    returnToPath = false;
                    //Debug
                }
            }
        }

        if (returnToPath)
        {
            brain.FollowPath(pttp);
            //Debug.Log("Pos Coords: " + brain.currentPosCoords.ToString() + ", TP Coords: " + tp.ToString());
        }
        else
        {
            FollowPlayer();
        }

        /*if (!returnToPath)  //If FollowPlayer() is being called
        {
            if (!pointsVisited.Contains(brain.currentPosCoords))
            {
                pointsVisited.Add(brain.currentPosCoords);
            }

            if (turnPoints.Count() > 0)
            {
                if (pointsVisited.Contains(turnPoints.PeekFront().posCoords) && pointsVisited[pointsVisited.Count - 1] != turnPoints.PeekFront().posCoords)
                {
                    PathToTurnPoint();
                    Debug.Log("ALMOST SKIPPED " + turnPoints.PeekFront().posCoords.ToString() + ". New path:");
                    foreach (Vector2? c in pttp)
                    {
                        Debug.Log(c.ToString());
                    }
                    returnToPath = true;
                }
            }            
        }*/

        #region standing still safety net
        //If enemy stands still for longer than a fraction of a second, just have them return to roam state.
        /*if (Vector3.Distance(transform.position, brain.movePoint.position) <= 0.05f)
        {
            stillTimer += Time.deltaTime;
        } 
        else
        {
            stillTimer = 0;
        }

        if (stillTimer > 1f)
        {
            Debug.Log("Aborting chase state. Stood still too long");
            brain.RequestRoamState();
        }*/

        //Alertness
        /*if (startSearchTimer)
        {
            searchTimer += Time.deltaTime;
        } else
        {
            searchTimer = 0;
        }

        if (searchTimer > searchTime)
        {
            Debug.Log("Enemy is no longer alert.");
            alert = false;
            startSearchTimer = false;
            searchTimer = 0f;
        }*/
        #endregion

        //DisplayEmote();
    }

    private void FollowPlayer()  //This function moves the enemy's move point in order to follow the player.
    {
        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            if (turnPoints.Count() > 0)  //If enemy saw player turn
            {
                if (Vector3.Distance(brain.currentPosCoords, turnPoints.PeekFront().posCoords) <= 0.5f)  //If enemy reaches player's last seen position before turning
                {
                    //if (alert && !startSearchTimer)
                    //{
                        //startSearchTimer = true;    //When the enemy reaches the next turn point, start the Alertness timer.
                        //if (searchTimer <= 0f)
                            //Debug.Log("Reached first turn point, search timer has started");
                    //}

                    switch (turnPoints.PeekFront().turnDir)
                    {
                        case (Direction.Up):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, 2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.PeekFront().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count() - 1));
                                turnPoints.PopFront();
                                //pointsVisited.Clear();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0) 
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }                                   
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.PeekFront().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count() - 1));
                                turnPoints.PopFront();
                                //pointsVisited.Clear();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.PeekFront().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count() - 1));
                                turnPoints.PopFront();
                                //pointsVisited.Clear();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                                }
                            }
                            break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.PeekFront().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count() - 1));
                                turnPoints.PopFront();
                                //pointsVisited.Clear();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                    //Debug
                                    Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                    foreach (Vector2? c in pttp)
                                    {
                                        Debug.Log(c.ToString());
                                    }
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                    //Debug
                                    Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                                }
                            }
                            break;
                    }
                }
                else
                {
                    MoveForward();  //If that point has not been reached, continue moving forward.
                }
            }
            else
            {
                MoveForward();  //If the enemy has not seen the player turn, just move forward.
            }                      
        }           
    }

    private void MoveForward()
    {
        switch (los.facingDir)  //Continue moving forward
        {
            case (Direction.Up):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, 2, 0);
                }
                else if (turnPoints.Count() <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (MoveForward if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Down):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, -2, 0);
                }
                else if (turnPoints.Count() <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (MoveForward if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Left):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(-2, 0, 0);
                }
                else if (turnPoints.Count() <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (MoveForward if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Right):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(2, 0, 0);
                }
                else if (turnPoints.Count() <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (MoveForward if statement)... Removing turn point from queue");
                    }
                }
                break;
        }
    }

    private void TurnAtPoint()
    {
        switch (turnPoints.PeekFront().turnDir)
        {
            case (Direction.Up):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, 2, 0);
                    //Debug
                    LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                    //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                    turnPoints.PopFront();
                }
                else if (turnPoints.Count() <= 0)
                {
                    //Debug
                    LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                    Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Down):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, -2, 0);
                    //Debug
                    LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                    //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                    turnPoints.PopFront();
                }
                else if (turnPoints.Count() <= 0)
                {
                    //Debug
                    LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                    Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Left):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(-2, 0, 0);
                    //Debug
                    LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                    //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                    turnPoints.PopFront();
                }
                else if (turnPoints.Count() <= 0)
                {
                    //Debug
                    LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                    Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                    }
                }
                break;
            case (Direction.Right):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(2, 0, 0);
                    //Debug
                    LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int playerCoordsX, out int playerCoordsY);
                    //Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                    turnPoints.PopFront();
                }
                else if (turnPoints.Count() <= 0)
                {
                    //Debug
                    LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                    Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                        //Debug
                        Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                        foreach (Vector2? c in pttp)
                        {
                            Debug.Log(c.ToString());
                        }
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                        //Debug
                        Debug.Log("Invalid path created (Turn if statement)... Removing turn point from queue");
                    }
                }
                break;
        }
    }

    private void PathToTurnPoint()
    {
        LevelSetup.grid.GetCoords(transform.position, out int posCoordsX, out int posCoordsY);
        LevelSetup.grid.GetCoords(turnPoints.PeekFront().playerPos, out int goalCoordsX, out int goalCoordsY);
        Vector2 posCoords = new Vector2(posCoordsX, posCoordsY);
        Vector2 goalCoords = new Vector2(goalCoordsX, goalCoordsY);

        brain.pathPointTargetIndex = 0;
        tp = turnPoints.PeekFront().posCoords;
        pttp = DjikstrasPathfinding.Instance.FindPath(posCoords, goalCoords);

        //If the path contains any teleport points, remove them.
        foreach (Vector2 telePt in GameManager.Instance.teleportPointCoords)
        {
            if (pttp.Contains(telePt))
            {
                pttp.Remove(telePt);
            }
        }

        if (pttp.Contains(brain.currentPosCoords))
        {
            pttp.Remove(brain.currentPosCoords);
        }
    }

    /*public void BecomeAlert()
    {
        alert = true;
        startSearchTimer = false;
        //searchTimer = 0f;
    }*/

    private void DisplayEmote()
    {
        if (turnPoints.Count() > 0 || los.canSeePlayer)
        {
            if (!emotes[0].enabled)
            {
                emotes[1].enabled = false;  //Disable question emote
                emotes[0].enabled = true;   //Enable exclam emote
            }           
        } else
        {
            if (!emotes[1].enabled)
            {
                emotes[0].enabled = false;  //Disable exclam emote
                emotes[1].enabled = true;   //Enable question emote
            }
        }
    }

    public struct TurnPoint
    {
        public Vector2 playerPos;
        public Vector2 posCoords;
        public Direction turnDir;

        public TurnPoint(Vector2 pos, Direction dir)
        {
            this.playerPos = pos;
            this.turnDir = dir;
            LevelSetup.grid.GetCoords(pos, out int x, out int y);
            this.posCoords = new Vector2(x, y);
        }
    }
    
}
