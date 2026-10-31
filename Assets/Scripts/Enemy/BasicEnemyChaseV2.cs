using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using UnityEngine.Windows;

public class BasicEnemyChaseV2 : MonoBehaviour
{
    //OLD SCRIPT

    //Components
    /*[SerializeField] BasicEnemy brain;
    Transform movePoint;
    LineOfSight los;

    //Important Variables
    public Deque<TurnPoint> turnPoints = new Deque<TurnPoint>();    //This Deque serves as the enemy's "memory". It stores the points that make up the player's path.
    public MemState memoryState;    //The value of this variable determines whether the enemy is currently recording the player's path or not.
    List<Vector2?> pttp;    //Holds the enemy's current Dijkstra path to follow if applicable.
    Vector2 tp;             //Target point of Dijkstra path
    [SerializeField] bool returnToPath; //Determines which kind of movement to use.
    [SerializeField] float stopTrackingTime;

    //Collision
    [SerializeField] LayerMask walls;

    //This function is called any time the player changes directions.
    private void StoreTurnPoint()
    {
        float distToPlayer = Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords);

        //Determines the enemy's "memory state", whether they should be recording the player's path or not.
        if (!los.canSeePlayer && distToPlayer >= 3f && memoryState == MemState.Recording)
        {
            if (distToPlayer >= 5f)
            {
                UpdateMemoryState(MemState.NotRecording);
            }
            else if (los.lostSightTimer > stopTrackingTime)
            {
                UpdateMemoryState(MemState.NotRecording);
            }
        }

        if (memoryState == MemState.Recording)
        {
            //Covers some edge cases
            if (turnPoints.Count() > 0)
            {
                //If player turns in more than one direction in the same position, only store the most recent direction for that position in the queue
                if (Vector3.Distance(brain.playerPosCoords, turnPoints.PeekBack().posCoords) <= 0.5f)
                {
                    turnPoints.PopBack();
                }

                if (turnPoints.Count() > 0) //If count is still greater than 0 in case we popped an element
                {
                    if (brain.playerPosCoords.y == brain.currentPosCoords.y || brain.playerPosCoords.x == brain.currentPosCoords.x)
                    {   
                        //Prevents delaying chase by popping unecessary turn points.
                        if (Vector3.Distance(brain.currentPosCoords, brain.playerPosCoords) < Vector3.Distance(brain.currentPosCoords, turnPoints.PeekBack().posCoords))
                        {
                            turnPoints.PopBack();
                        }
                    }
                }               
            }

            //Enemy records where player turned.
            turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
        }
    }

    //This is called after an enemy uses a teleport point to find their way back to the player's path.
    private void ReturnToPath()
    {
        if (turnPoints.Count() > 0)
        {
            //Find path to next target point
            PathToTurnPoint();

            if (pttp.Count > 0)
            {
                //If the path created is valid, follow that path
                returnToPath = true;
            }
            else
            {
                //If the path created is invalid, discard the target point
                returnToPath = false;
                turnPoints.PopFront();
            }
        } else
        {
            //If there is no leads to the player's path, return to roaming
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
        movePoint = brain.movePoint;
        los = brain.GetComponent<LineOfSight>();

        //UI
        if (!brain.showEmote)
        {
            brain.ShowHideEmote(true);
        }

        //Add player's initial position to turn points queue
        SpottedPlayer();
        returnToPath = false;        
    }

    private void OnDestroy()
    {
        //Unsubscribe from events
        EventBus.Unsubscribe(EventType.PlayerChangeDir, StoreTurnPoint);
        EventBus.Unsubscribe(EventType.EnemyUseTeleport, ReturnToPath);
    }

    private void Update()
    {
        //This whole block only exists to prevent path oscillating, making chases more efficient

        if (returnToPath && Vector3.Distance(brain.currentPosCoords, tp) <= 0.05f)  //If returnToPath is true, and enemy has reached their target point
        {
            if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)  //If enemy is at move point, meaning they can decide their next move
            {
                if (Vector3.Distance(tp, turnPoints.PeekFront().posCoords) <= 0.05f)    //Make sure the point that we're at is still first in the turnPoints queue
                {
                    //Turn in the desired direction, then continue on path
                    #region Process turn point

                    switch (turnPoints.PeekFront().turnDir)
                    {
                        //The content is the same in every case, only thing that varies is the direction that the movePoint is moved in.
                        case (Direction.Up):

                            //Is the cell that the player is trying to move to walkable? Or is it blocked by a wall?
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                //If not blocked, turn and move in the desired direction
                                movePoint.position += new Vector3(0, 2, 0);
                                //Pop the first point in turnPoints
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //If the cell is unwalkable, and there are no more leads to the player's path, just return to roaming state.
                                brain.RequestRoamState();
                            }
                            else
                            {
                                //If the cell is unwalkable but there are still leads to the player's path, run Dijkstra's and find a path to the next lead point.

                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                turnPoints.PopFront();
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;

                        default:
                            turnPoints.PopFront();
                            break;
                    }

                    #endregion

                    // We have finished processing the turn point and are no longer actively returning to it.
                    returnToPath = false;
                }
                else
                {
                    //The point that the enemy just reached is not first in the turnPoints queue, so discard that point.
                    turnPoints.PopFront();
                    returnToPath = false;
                }
            }

            //Return to avoid calling the next block in the same frame.
            return;
        }


        // Choose between the two primary movement behaviors:

        if (returnToPath)
        {
            // If returnToPath is true, follow the Dijkstra path back to the player's trail.
            brain.FollowPath(pttp);
        }
        else
        {
            //Otherwise, continue normal turn point based chasing.
            FollowPlayer();
        }
    }

    //Call this function any time the player steps into the enemy's line of sight.
    public void SpottedPlayer()
    {
        turnPoints.Clear();
        turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
    }

    private void FollowPlayer()  //This function moves the enemy's move point in order to follow the player.
    {
        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            if (turnPoints.Count() > 0)  //If enemy saw player turn somewhere
            {
                if (Vector3.Distance(brain.currentPosCoords, turnPoints.PeekFront().posCoords) <= 0.5f)  //If enemy reaches player's last seen position before turning
                {
                    #region Process turn point

                    switch (turnPoints.PeekFront().turnDir)
                    {
                        //The content is the same in every case, only thing that varies is the direction that the movePoint is moved in.
                        case (Direction.Up):

                            //Is the cell that the player is trying to move to walkable? Or is it blocked by a wall?
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                //If not blocked, turn and move in the desired direction
                                movePoint.position += new Vector3(0, 2, 0);
                                //Pop the first point in turnPoints, and run ChoosePfMode() to see which movement we should use towards next point in queue.
                                ChoosePfMode(turnPoints.PopFront());
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                //If the cell is unwalkable, and there are no more leads to the player's path, just return to roaming state.
                                brain.RequestRoamState();
                            }
                            else
                            {
                                //If the cell is unwalkable but there are still leads to the player's path, run Dijkstra's and find a path to the next lead point.

                                PathToTurnPoint();

                                if (pttp.Count > 0) 
                                {
                                    returnToPath = true;
                                }                                   
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                ChoosePfMode(turnPoints.PopFront());
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                ChoosePfMode(turnPoints.PopFront());
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                ChoosePfMode(turnPoints.PopFront());
                            }
                            else if (turnPoints.Count() <= 0)
                            {
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();

                                if (pttp.Count > 0)
                                {
                                    returnToPath = true;
                                }
                                else
                                {
                                    returnToPath = false;
                                    turnPoints.PopFront();
                                }
                            }
                            break;
                    }

                    #endregion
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
        #region Move enemy forward in current direction

        switch (los.facingDir)  //Continue moving forward
        {
            //The content is the same in every case, only thing that varies is the direction that the movePoint is moved in.
            case (Direction.Up):

                //Is the cell that the player is trying to move to walkable? Or is it blocked by a wall?
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                {
                    //If not blocked, turn and move in the desired direction
                    movePoint.position += new Vector3(0, 2, 0);
                }
                else if (turnPoints.Count() <= 0)
                {
                    //If the cell is unwalkable, and there are no more leads to the player's path, just return to roaming state.
                    brain.RequestRoamState();
                }
                else
                {
                    //If the cell is unwalkable but there are still leads to the player's path, run Dijkstra's and find a path to the next lead point.

                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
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
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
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
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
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
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();

                    if (pttp.Count > 1)
                    {
                        returnToPath = true;
                    }
                    else
                    {
                        returnToPath = false;
                        turnPoints.PopFront();
                    }
                }
                break;
        }

        #endregion
    }

    //Change memory state
    public void UpdateMemoryState(MemState memState)
    {
        memoryState = memState;
    }

    private void ChoosePfMode(TurnPoint origin) //This function tells us whether to use Dijkstra's pathfinding or FollowPlayer()
    {
        //If for any reason a point that cannot be reached by traveling in a straight line is added to turnPoints, use Dijkstra's pathfinding instead of FollowPlayer()

        if (turnPoints.Count() > 0)
        {
            if (origin.posCoords.x == turnPoints.PeekFront().posCoords.x || origin.posCoords.y == turnPoints.PeekFront().posCoords.y)
            {
                return;
            }
            else
            {
                PathToTurnPoint();

                if (pttp.Count > 0)
                {
                    returnToPath = true;
                }
                else
                {
                    returnToPath = false;
                    turnPoints.PopFront();
                }
            }
        }
    }

    private void PathToTurnPoint()  //This function finds a path to the next point in the turnPoints queue using Dijkstra's.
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

        //If the path contains the enemy's current position, remove it as well.
        if (pttp.Contains(brain.currentPosCoords))
        {
            pttp.Remove(brain.currentPosCoords);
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

    public enum MemState
    {
        Recording,
        NotRecording,
    }
    */
}
