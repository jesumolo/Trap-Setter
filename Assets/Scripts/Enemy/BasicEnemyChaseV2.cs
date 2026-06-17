using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class BasicEnemyChaseV2 : MonoBehaviour
{
    [SerializeField] BasicEnemy brain;

    float speed;
    Transform movePoint;
    LineOfSight los;

    Queue<TurnPoint> turnPoints = new Queue<TurnPoint>();
    List<Vector2?> pttp;
    Vector2 tp;
    float stillTimer = 0;
    [SerializeField] bool returnToPath;

    [SerializeField] LayerMask walls;

    private void StoreTurnPoint()
    {
        //Version triggered when player turns

        if (los.canSeePlayer || los.lostSightTimer <= 0.4f) //If the enemy can see the player, or if the player has been out of sight for less than a fraction of a second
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

            if (turnPoints.Count > 0) 
            {
                //If player turns in more than one direction in the same position, only store the most recent direction for that position in the queue
                if (Vector3.Distance(PlayerMovement.player.transform.position, turnPoints.Peek().playerPos) <= 0.5f)
                {
                    turnPoints.Dequeue();                    
                    turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                    //Debug
                    LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
                    if (los.canSeePlayer)
                        Debug.Log(gameObject.name + " can see the player. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
                    else
                        Debug.Log(gameObject.name + " Can't see player, but under lost sight timer. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
                }
                else
                {
                   
                    //Enemy records where player turned.
                    turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                    //Debug
                    LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
                    if (los.canSeePlayer)
                        Debug.Log(gameObject.name + " can see the player. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
                    else
                        Debug.Log(gameObject.name + " Can't see player, but under lost sight timer. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");                   
                }
            }
            else
            {
               
                //Enemy records where player turned.
                turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
                //Debug
                LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
                if (los.canSeePlayer)
                    Debug.Log(gameObject.name + " can see the player. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
                else
                    Debug.Log(gameObject.name + " Can't see player, but under lost sight timer. Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
            }
        }
    }

    private void Start()
    {
        //Subscribe to events
        //EventBus.Subscribe(EventType.LostSightOfPlayer, StoreTurnPoint);
        EventBus.Subscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void OnEnable()
    {
        speed = brain.speed;
        movePoint = brain.movePoint;
        los = brain.GetComponent<LineOfSight>();

        //Add player's initial position to turn points queue
        returnToPath = false;
        turnPoints.Clear();
        turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
        //Debug
        Debug.Log(gameObject.name + " SPOTTED PLAYER!");
        LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerCoordsX, out int playerCoordsY);
        Debug.Log("Point added to queue: (Pos: (" + playerCoordsX + ", " + playerCoordsY + "), Dir: " + PlayerMovement.player.GetComponent<PlayerMovement>().currentDir.ToString() + ", Queue Size: " + turnPoints.Count.ToString() + ")");
    }

    private void OnDestroy()
    {
        //Unsubscribe from events
        //EventBus.Unsubscribe(EventType.LostSightOfPlayer, StoreTurnPoint);
        EventBus.Unsubscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void Update()
    {
        if (returnToPath && Vector3.Distance(transform.position, tp) <= 0.05f)
        {
            returnToPath = false;
        }

        if (returnToPath)
        {
            brain.FollowPath(pttp);
        }
        else
        {
            FollowPlayer();
        }

        //If enemy stands still for longer than half a second, just have them return to roam state.
        if (Vector3.Distance(transform.position, brain.movePoint.position) <= 0.05f)
        {
            stillTimer += Time.deltaTime;
        } 
        else
        {
            stillTimer = 0;
        }

        if (stillTimer > 0.25f)
        {
            Debug.Log("Aborting chase state. Stood still too long");
            brain.RequestRoamState();
        }
    }

    private void FollowPlayer()  //This function moves the enemy's move point in order to follow the player.
    {
        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            if (turnPoints.Count > 0)  //If enemy saw player turn
            {
                if (Vector3.Distance(transform.position, turnPoints.Peek().playerPos) <= 0.5f)  //If enemy reaches player's last seen position before turning
                {
                    switch (turnPoints.Peek().turnDir)
                    {
                        case (Direction.Up):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, 2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.Peek().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.Dequeue();   //Keep
                            }
                            else if (turnPoints.Count <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                //If the enemy gets stuck, but there's still points in the queue, employ Pathfinding to find a path to the next point, then follow the path all the way to that point until they reach it, then return to FollowPlayer script.
                                //PSEUDOCODE
                                //create boolean called returnToPath, set true in this else block
                                //in update, if returnToPath is true, it will call a pathfinding function, else, it will call FollowPlayer()
                                //At the start of this function, set returnToPath to false
                                PathToTurnPoint();
                                returnToPath = true;
                                //Debug
                                Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                foreach (Vector2? c in pttp) 
                                {
                                    Debug.Log(c.ToString());
                                }

                            }
                            break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.Peek().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.Dequeue();
                            }
                            else if (turnPoints.Count <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();
                                returnToPath = true;
                                //Debug
                                Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                foreach (Vector2? c in pttp)
                                {
                                    Debug.Log(c.ToString());
                                }
                            }
                                break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.Peek().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.Dequeue();
                            }
                            else if (turnPoints.Count <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();
                                returnToPath = true;
                                //Debug
                                Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                foreach (Vector2? c in pttp)
                                {
                                    Debug.Log(c.ToString());
                                }
                            }
                            break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                //Debug
                                LevelSetup.grid.GetCoords(turnPoints.Peek().playerPos, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Enemy turned " + turnPoints.Peek().turnDir.ToString() + " at (" + playerCoordsX + ", " + playerCoordsY + "). Remaining queue size: " + (turnPoints.Count - 1));
                                turnPoints.Dequeue();
                            }
                            else if (turnPoints.Count <= 0)
                            {
                                //Debug
                                LevelSetup.grid.GetCoords(transform.position, out int playerCoordsX, out int playerCoordsY);
                                Debug.Log("Bro hit the wall at (" + playerCoordsX + ", " + playerCoordsY + ") facing " + los.facingDir.ToString() + ". Returning to Roam State");
                                brain.RequestRoamState();
                            }
                            else
                            {
                                PathToTurnPoint();
                                returnToPath = true;
                                //Debug
                                Debug.Log("Returning to path (Turn if statement)... Path to next turn point: ");
                                foreach (Vector2? c in pttp)
                                {
                                    Debug.Log(c.ToString());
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
                else if (turnPoints.Count <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();
                    returnToPath = true;
                    Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                    foreach (Vector2? c in pttp)
                    {
                        Debug.Log(c.ToString());
                    }
                }
                break;
            case (Direction.Down):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, -2, 0);
                }
                else if (turnPoints.Count <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();
                    returnToPath = true;
                    Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                    foreach (Vector2? c in pttp)
                    {
                        Debug.Log(c.ToString());
                    }
                }
                break;
            case (Direction.Left):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(-2, 0, 0);
                }
                else if (turnPoints.Count <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();
                    returnToPath = true;
                    Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                    foreach (Vector2? c in pttp)
                    {
                        Debug.Log(c.ToString());
                    }
                }
                break;
            case (Direction.Right):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(2, 0, 0);
                }
                else if (turnPoints.Count <= 0)
                {
                    Debug.Log("Enemy hit the wall moving forward, returning to roam state.");
                    brain.RequestRoamState();
                }
                else
                {
                    PathToTurnPoint();
                    returnToPath = true;
                    Debug.Log("Returning to path (MoveForward if statement)... Path to next turn point: ");
                    foreach (Vector2? c in pttp)
                    {
                        Debug.Log(c.ToString());
                    }
                }
                break;
        }
    }

    private void PathToTurnPoint()
    {
        LevelSetup.grid.GetCoords(transform.position, out int posCoordsX, out int posCoordsY);
        LevelSetup.grid.GetCoords(turnPoints.Peek().playerPos, out int goalCoordsX, out int goalCoordsY);
        Vector2 posCoords = new Vector2(posCoordsX, posCoordsY);
        Vector2 goalCoords = new Vector2(goalCoordsX, goalCoordsY);

        brain.pathPointTargetIndex = 0;
        tp = turnPoints.Peek().playerPos;
        pttp = DjikstrasPathfinding.Instance.FindPath(posCoords, goalCoords);
    }

    public struct TurnPoint
    {
        public Vector2 playerPos;
        public Direction turnDir;

        public TurnPoint(Vector2 pos, Direction dir)
        {
            this.playerPos = pos;
            this.turnDir = dir;
        }
    }
    
}
