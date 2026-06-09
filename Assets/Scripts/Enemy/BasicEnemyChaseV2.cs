using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class BasicEnemyChaseV2 : MonoBehaviour
{
    [SerializeField] BasicEnemy brain;
    //LineOfSight los;
    public Direction facingDir;
    float speed;
    Transform movePoint;
    LineOfSight los;

    //Player info
    Direction playerDir;
    Vector2 playerPos;
    bool reachedPlayerPos = false;
    Queue<TurnPoint> turnPoints = new Queue<TurnPoint>();
    Queue<Vector2> playerPositions = new Queue<Vector2>();
    Queue<Direction> playerTurnQueue = new Queue<Direction>();
    //Queue<Dictionary<Vector2, Direction>> = new Queue<new Dictionary<Vector2, Direction>>();
    //float xDistToPlayer, yDistToPlayer;

    //FollowPath()
    //int pathPointTargetIndex = 0;

    [SerializeField] LayerMask walls;

    private void StoreTurnPoint()
    {
        if (los.canSeePlayer || los.lostSightTimer <= 0.25f) //If the enemy can see the player, or if the player has been out of sight for less than a quarter second
        {
            Debug.Log("Player turned!");    //Enemy records where player turned.
            turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
        }
        
        //playerPos = PlayerMovement.player.transform.position;
        //playerPositions.Enqueue(playerPos);
        //Debug.Log("Player position added to queue: " + playerPos.x + ", " + playerPos.y);
        //xDistToPlayer = playerPos.x - transform.position.x;
        //yDistToPlayer = playerPos.y - transform.position.y;
        //playerDir = PlayerMovement.player.GetComponent<PlayerMovement>().currentDir;       
        //Add player's current position and direction they turned in the queue.
    }

    private void Start()
    {
        //Subscribe to events
        EventBus.Subscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void OnEnable()
    {
        //Get initial direction the object is facing
        facingDir = brain.GetComponent<LineOfSight>().facingDir;

        speed = brain.speed;
        movePoint = brain.movePoint;
        los = brain.GetComponent<LineOfSight>();

        //Gets player's initial position when seen
        playerPos = PlayerMovement.player.transform.position;
        Debug.Log("Chase state enabled.");
        Debug.Log("Player position: " + playerPos.x + ", " + playerPos.y);
        playerPositions.Enqueue(playerPos);
        //xDistToPlayer = playerPos.x - transform.position.x;
        //yDistToPlayer = playerPos.y - transform.position.y;
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void Update()
    {
        //Check if enemy has reached player's last seen position before turning
        /*if (playerPositions.Count > 0)
        {
            if (Vector3.Distance(transform.position, playerPositions.Peek()) <= 0.05f)
            {
                reachedPlayerPos = true;
            }
        }*/

        FollowPlayer();
    }

    private void FollowPlayer()  //This function moves the enemy's move point in order to follow the player.
    {
        //NOTE: Instead of checking if player is in sight or not to get facing dir, check how long they've been out of sight for. If only for a little, enemy will continue to chase player without seeing them turn.

        #region shit code
        /*if (playerPositions.Count > 0) //if (Vector3.Distance(transform.position, playerPos) <= 0.05f)
        {
            if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
            {
                if (Vector3.Distance(transform.position, playerPositions.Peek()) > 0.05f)
                {
                    if (Mathf.Abs(xDistToPlayer) <= 0.05f)  //If this is true, then the enemy will start by following on the y-axis
                    {
                        if (yDistToPlayer < 0)
                        {
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                            }
                        }
                        else if (yDistToPlayer > 0)
                        {
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, 2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, 2, 0);
                            }
                        }
                    }
                    else if (Mathf.Abs(yDistToPlayer) <= 0.05f) //If this is true, then the enemy will start by following on the x-axis
                    {
                        if (xDistToPlayer < 0)
                        {
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                            }
                        }
                        else if (xDistToPlayer > 0)
                        {
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                            }
                        }
                    }
                } else
                {
                    playerPositions.Dequeue();
                }
                
            }*/
        #endregion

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
                                turnPoints.Dequeue();
                                //playerTurnQueue.Dequeue();
                                //playerPositions.Dequeue();
                                //reachedPlayerPos = false;
                                //facingDir = brain.GetComponent<LineOfSight>().facingDir;
                            }
                                break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                turnPoints.Dequeue();
                                //playerTurnQueue.Dequeue();
                                //playerPositions.Dequeue();
                                //reachedPlayerPos = false;
                                //facingDir = brain.GetComponent<LineOfSight>().facingDir;
                            }
                                break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                turnPoints.Dequeue();
                                //playerTurnQueue.Dequeue();
                                //playerPositions.Dequeue();
                                //reachedPlayerPos = false;
                                //facingDir = brain.GetComponent<LineOfSight>().facingDir;
                            }
                               break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                turnPoints.Dequeue();
                                //playerTurnQueue.Dequeue();
                                //playerPositions.Dequeue();
                                //reachedPlayerPos = false;
                                //facingDir = brain.GetComponent<LineOfSight>().facingDir;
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
                else
                {
                    brain.RequestRoamState();
                }
                break;
            case (Direction.Down):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(0, -2, 0);
                }
                else
                {
                    brain.RequestRoamState();
                }
                break;
            case (Direction.Left):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(-2, 0, 0);
                }
                else
                {
                    brain.RequestRoamState();
                }
                break;
            case (Direction.Right):
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                {
                    movePoint.position += new Vector3(2, 0, 0);
                }
                else
                {
                    brain.RequestRoamState();
                }
                break;
        }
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
