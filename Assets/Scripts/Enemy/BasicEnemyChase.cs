using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyChase : MonoBehaviour
{
    //THIS SCRIPT IS CURRENTLY NOT IN USE, USING "BasicEnemyChaseV2" instead.

    [SerializeField] BasicEnemy brain;
    float speed;
    Transform movePoint;

    List<Vector2?> pathToPlayer = new();
    Vector2 playerTargetPos;
    float calcTimer = 0f;
    float recalcTime = 1f;
    bool recalcPath;

    //FollowPath()
    int pathPointTargetIndex = 0;

    private void OnEnable()
    {
        speed = brain.speed;
        movePoint = brain.movePoint;

        //generate initial path
        recalcPath = true;
    }

    private void Update()
    {
        if (recalcPath)
        {
            playerTargetPos = brain.playerPosCoords;
            pathToPlayer = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, playerTargetPos);            

            if (pathToPlayer != null) 
            {
                if (pathToPlayer.Count > 0)
                {
                    pathPointTargetIndex = 1;
                }
                else
                {
                    pathPointTargetIndex = 0;
                }
            }          

                recalcPath = false;
        }

        FollowPath(pathToPlayer);

        calcTimer += Time.deltaTime;

        if (calcTimer > recalcTime)
        {
            recalcPath = true;
            calcTimer = 0f;
        }

        Vector2 tpCoords = LevelSetup.grid.GetWorldPos((int)playerTargetPos.x, (int)playerTargetPos.y);
        Vector2 tpWorldPos = new Vector2(tpCoords.x + LevelSetup.grid.cellSize / 2, tpCoords.y + LevelSetup.grid.cellSize / 2);

        if (Vector3.Distance(transform.position, tpWorldPos) <= 0.05f)
        {
            recalcPath = true;
        }

    }

    private void FollowPath(List<Vector2?> path)
    {

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f)
        {
            if (path != null)
            {
                Vector2 mpCoords = new();
                if (pathPointTargetIndex < path.Count && pathPointTargetIndex >= 0)
                {
                    mpCoords = LevelSetup.grid.GetWorldPos((int)path[pathPointTargetIndex].Value.x, (int)path[pathPointTargetIndex].Value.y);
                }
                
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
}
