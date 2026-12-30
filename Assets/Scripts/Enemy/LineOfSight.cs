using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineOfSight : MonoBehaviour
{
    //This script mainly manages the transitions to the "Chase" state, as that transition is triggered when the player is in sight.

    BasicEnemy brain;
    //BasicEnemyChaseV2 chase;

    [SerializeField] Transform wanderRange;
    [SerializeField] Transform origin;
    [SerializeField] Transform movePoint;
    [SerializeField] float losLength = 14f;
    Vector2 vectorDir;
    public Direction facingDir;

    [SerializeField] LayerMask visibleLayers;
    public bool canSeePlayer;
    bool lostSightOfPlayer;
    public float lostSightTimer;

    private void Start()
    {
        brain = GetComponent<BasicEnemy>();
        //chase = GetComponent<BasicEnemyChaseV2>();
    }

    private void Update()
    {
        #region Direction Facing Manager

        var xPosMovDif = Mathf.Abs(transform.position.x - movePoint.position.x);
        var yPosMovDif = Mathf.Abs(transform.position.y - movePoint.position.y);

        if (xPosMovDif <= 0.05f && transform.position.y > movePoint.position.y)
        {
            wanderRange.localPosition = new Vector2(-5, -1);
            origin.localPosition = Vector2.down/2;
            vectorDir = Vector2.down;
            facingDir = Direction.Down;
        }           
        if (xPosMovDif <= 0.05f && transform.position.y < movePoint.position.y)
        {
            wanderRange.localPosition = new Vector2(5, 1);
            origin.localPosition = Vector2.up/2;
            vectorDir = Vector2.up;
            facingDir = Direction.Up;
        }            
        if (yPosMovDif <= 0.05f && transform.position.x > movePoint.position.x)
        {
            wanderRange.localPosition = new Vector2(-1, 5);
            origin.localPosition = Vector2.left/2;
            vectorDir = Vector2.left;
            facingDir = Direction.Left;
        }           
        if (yPosMovDif <= 0.05f && transform.position.x < movePoint.position.x)
        {
            wanderRange.localPosition = new Vector2(1, -5);
            origin.localPosition = Vector2.right/2;
            vectorDir = Vector2.right;
            facingDir = Direction.Right;
        }

        #endregion

        if (brain.currentState == BasicEnemy.State.Roam)
        {
            lostSightTimer = 0;
        }

        if (lostSightOfPlayer && brain.currentState == BasicEnemy.State.Chase)
        {
            lostSightTimer += Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(origin.position, vectorDir, losLength, visibleLayers);

        if (hit.collider != null)
        {
            canSeePlayer = hit.collider.CompareTag("Player");

            if (canSeePlayer)
            {
                Debug.DrawRay(origin.position, vectorDir, Color.green);

                //If enemy sees the player, request the chase state from the "brain" script.
                if (brain.currentState != BasicEnemy.State.Chase)
                    brain.RequestChaseState();

                //If the enemy's "memory state" is not "Recording", Switch to that, in order to record the player's path.
                //if (chase.memoryState != BasicEnemyChaseV2.MemState.Recording)
                   // chase.UpdateMemoryState(BasicEnemyChaseV2.MemState.Recording);

                if (lostSightOfPlayer)
                {
                    //chase.SpottedPlayer();
                }                    

                lostSightOfPlayer = false;
                lostSightTimer = 0;

            } else
            {
                Debug.DrawRay(origin.position, vectorDir, Color.red);

                //If enemy is in the chase state and player is not in sight, then it means the enemy lost sight of the player.
                if (brain.currentState == BasicEnemy.State.Chase)
                {
                    lostSightOfPlayer = true;
                }                
            }
        }       
    }

    public Vector2 GetOppositeDirVector(Direction dir)
    {
        switch (dir)
        {
            case Direction.Left:
                return new Vector2(1, 0);
            case Direction.Right:
                return new Vector2(-1, 0);
            case Direction.Up:
                return new Vector2(0, -1);
            case Direction.Down:
                return new Vector2(0, 1);
        }
        
        //Should never return this
        return new Vector2(-1, -1);
    }
}
