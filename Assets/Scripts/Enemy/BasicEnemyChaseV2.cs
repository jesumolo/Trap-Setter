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

    [SerializeField] LayerMask walls;

    private void StoreTurnPoint()
    {
        if (los.canSeePlayer || los.lostSightTimer <= 0.25f) //If the enemy can see the player, or if the player has been out of sight for less than a quarter second
        {
            Debug.Log("Player turned!");    //Enemy records where player turned.
            turnPoints.Enqueue(new TurnPoint(PlayerMovement.player.transform.position, PlayerMovement.player.GetComponent<PlayerMovement>().currentDir));
        }
    }

    private void Start()
    {
        //Subscribe to events
        EventBus.Subscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void OnEnable()
    {
        speed = brain.speed;
        movePoint = brain.movePoint;
        los = brain.GetComponent<LineOfSight>();
    }

    private void OnDestroy()
    {
        //Unsubscribe from events
        EventBus.Unsubscribe(EventType.PlayerChangeDir, StoreTurnPoint);
    }

    private void Update()
    {
        FollowPlayer();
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
                                turnPoints.Dequeue();
                            }
                                break;
                        case (Direction.Down):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0, -2, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(0, -2, 0);
                                turnPoints.Dequeue();
                            }
                                break;
                        case (Direction.Left):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(-2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(-2, 0, 0);
                                turnPoints.Dequeue();
                            }
                               break;
                        case (Direction.Right):
                            if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(2, 0, 0), 0.2f, walls))
                            {
                                movePoint.position += new Vector3(2, 0, 0);
                                turnPoints.Dequeue();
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
