using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineOfSight : MonoBehaviour
{
    BasicEnemy brain;
    BasicEnemyChaseV2 chase;

    [SerializeField] Transform origin;
    [SerializeField] Transform movePoint;
    Vector2 vectorDir;
    public Direction facingDir;

    //Player info (Store while visible)
    public Vector2 playerLastPos;
    public Direction playerLastDir;

    [SerializeField] LayerMask visibleLayers;
    public bool canSeePlayer;
    bool lostSightOfPlayer;
    public float lostSightTimer;
    [SerializeField] float returnToRoamTime;

    private void Start()
    {
        brain = GetComponent<BasicEnemy>();
        chase = GetComponent<BasicEnemyChaseV2>();
    }

    private void Update()
    {
        #region Direction Facing Manager

        var xPosMovDif = Mathf.Abs(transform.position.x - movePoint.position.x);
        var yPosMovDif = Mathf.Abs(transform.position.y - movePoint.position.y);

        if (xPosMovDif <= 0.05f && transform.position.y > movePoint.position.y)
        {
            origin.localPosition = Vector2.down/2;
            vectorDir = Vector2.down;
            facingDir = Direction.Down;
        }           
        if (xPosMovDif <= 0.05f && transform.position.y < movePoint.position.y)
        {
            origin.localPosition = Vector2.up/2;
            vectorDir = Vector2.up;
            facingDir = Direction.Up;
        }            
        if (yPosMovDif <= 0.05f && transform.position.x > movePoint.position.x)
        {
            origin.localPosition = Vector2.left/2;
            vectorDir = Vector2.left;
            facingDir = Direction.Left;
        }           
        if (yPosMovDif <= 0.05f && transform.position.x < movePoint.position.x)
        {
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

        /*if (lostSightTimer > returnToRoamTime)
        {
            //brain.RequestRoamState();
            lostSightTimer = 0;
            lostSightOfPlayer = false;
        }*/

    }

    private void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(origin.position, vectorDir, Mathf.Infinity, visibleLayers);

        if (hit.collider != null)
        {
            canSeePlayer = hit.collider.CompareTag("Player");

            //if (brain.currentState == BasicEnemy.State.Chase)
                //Debug.Log(hit.collider.name);

            if (canSeePlayer)
            {
                Debug.DrawRay(origin.position, vectorDir, Color.green);

                if (brain.currentState == BasicEnemy.State.Roam)
                    brain.RequestChaseState();

                //if (brain.currentState == BasicEnemy.State.Chase)
                    //chase.BecomeAlert();

                lostSightOfPlayer = false;
                lostSightTimer = 0;
                playerLastPos = PlayerMovement.player.transform.position;
                playerLastDir = PlayerMovement.player.GetComponent<PlayerMovement>().currentDir;
                //Debug.Log("Spotted player");

            } else
            {
                Debug.DrawRay(origin.position, vectorDir, Color.red);
                if (brain.currentState == BasicEnemy.State.Chase)
                {
                    //Debug.Log("Lost sight of player");
                    lostSightOfPlayer = true;
                    //Alert other scripts that player is out of sight
                    //EventBus.Raise(EventType.LostSightOfPlayer);
                }                
            }
        }       
    }
}
