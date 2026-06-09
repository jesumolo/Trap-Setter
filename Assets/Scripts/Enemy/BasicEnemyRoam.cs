using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using static CodeMonkey.Utils.World_Mesh;

public class BasicEnemyRoam : MonoBehaviour
{
    [SerializeField] BasicEnemy brain;
    //DjikstrasPathfinding pf;
    float speed;
    Transform movePoint;

    [SerializeField] List<Vector2> roamPathPoints = new();
    //List<Vector2?> lastPathToTarg;
    //List<Vector2?> pathToNewStartPoint = null;
    List<Vector2?> pathToTarget = new();
    Vector2 targetPoint;
    //int startIndex = 0;
    int currentTargetIndex = 1;

    //FollowPath()
    int pathPointTargetIndex = 0;

    //Recalculate Path
    bool recalcPath = false;

    private void OnEnable()
    {
        //Get components from Brain script
        //pf = brain.pf;
        speed = brain.speed;
        movePoint = brain.movePoint;

        //Generate initial path
        recalcPath = true;

        Debug.Log("Roam state enabled");
    }

    private void Update()
    {
        #region hidden code
        //pf.levelGrid.GetCoords(transform.position, out int currentPosX, out int currentPosY);
        //Vector2 currentPosCoords = new Vector2(currentPosX, currentPosY);

        //Revisit this way to calculate path. Right now it is calculating every frame. Try event based logic in order to only calculate when needed.
        //targetPoint = roamPathPoints[currentTargetIndex];   //Sets target point
        //pathToTarget = pf.FindPath(roamPathPoints[startIndex], targetPoint);    //Finds path to target point
        #endregion

        #region oldcode
        /*if (pathToTarget != lastPathToTarg && pathToTarget[startIndex] != currentPosCoords)
        {
            pathToNewStartPoint = pf.FindPath(currentPosCoords, roamPathPoints[startIndex]);
            //This path would only be calculated on the frame when the path is recalculated. While the enemy follows this path, the main path should be paused until it reaches the goal.
        }

        if (pathToNewStartPoint == null)
        {
            FollowPath(pathToTarget, movePoint, transform); //Follows path to target point

            Vector2 tpCoords = pf.levelGrid.GetWorldPos((int)targetPoint.x, (int)targetPoint.y);
            Vector2 tpWorldPos = new Vector2(tpCoords.x + pf.levelGrid.cellSize / 2, tpCoords.y + pf.levelGrid.cellSize / 2);

            if (Vector3.Distance(transform.position, tpWorldPos) <= 0.05f)
            {
                if (currentTargetIndex < roamPathPoints.Count - 1)  //If already reached target point, change target point to next point in path
                {
                    startIndex++;
                    currentTargetIndex++;
                    pathPointTargetIndex = 0;

                }
                else
                {                                                  //If there is no next point, loop the path
                    startIndex = 0;
                    currentTargetIndex = 1;
                    pathPointTargetIndex = 0;
                }

            }
        }
        else
        {
            FollowPath(pathToNewStartPoint, movePoint, transform);

            Vector2 newSpCoords = pf.levelGrid.GetWorldPos((int)targetPoint.x, (int)targetPoint.y);
            Vector2 newSpWorldPos = new Vector2(newSpCoords.x + pf.levelGrid.cellSize / 2, newSpCoords.y + pf.levelGrid.cellSize / 2);

            if (Vector3.Distance(transform.position, newSpWorldPos) <= 0.05f)
            {
                pathToNewStartPoint = null;
            }
        }*/
        #endregion

        if (recalcPath)
        {
            targetPoint = roamPathPoints[currentTargetIndex];
            pathToTarget = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, targetPoint);
            pathPointTargetIndex = 0;
            recalcPath = false;
        }

        if (pathToTarget == null)   //This is meant to find a new goal cell if the current one is unreachable
        {
            roamPathPoints[currentTargetIndex] = FindNewGoalCell();
            recalcPath = true;
            return;
        }

        FollowPath(pathToTarget); //Follows path to target point

        Vector2 tpCoords = LevelSetup.grid.GetWorldPos((int)targetPoint.x, (int)targetPoint.y);
        Vector2 tpWorldPos = new Vector2(tpCoords.x + LevelSetup.grid.cellSize / 2, tpCoords.y + LevelSetup.grid.cellSize / 2);

        if (Vector3.Distance(transform.position, tpWorldPos) <= 0.05f)
        {
            if (currentTargetIndex < roamPathPoints.Count - 1)  //If already reached target point, change target point to next point in path
            {
                //startIndex++;
                currentTargetIndex++;
                recalcPath = true;

            } else
            {                               //If there is no next point, loop the path
                //startIndex = 0;
                currentTargetIndex = 1;
                recalcPath = true;
            }
            
        }

    }

    private void FollowPath(List<Vector2?> path)
    {
        //transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);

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

    //TODO: Revisit this function once the game loop is more solidified, not sure exactly how I want it to work yet.
    private Vector2 FindNewGoalCell()
    {
        //Order: Top neighbor, bottom neighbor, left neighbor, right neighbor
        DjikstrasPathfinding.CellNode[] neighbors = DjikstrasPathfinding.Instance.CheckNeighbors(new DjikstrasPathfinding.CellNode(targetPoint));

        List<Vector2?>[] potentialPaths = new List<Vector2?>[4];

        //Populate array with all the potential paths that the enemy could take to a new goal node
        for (int i = 0; i < potentialPaths.Length; i++)
        {
            if (neighbors[i] != null)
            {
                potentialPaths[i] = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, neighbors[i].cell);
            }
        }

        List<Vector2?> shortest = null;
        foreach (List<Vector2?> potPath in potentialPaths) //Gets shortest path out of all potential paths
        {
            if (potPath != null)
            {
                if (shortest == null || potPath.Count < shortest.Count)
                {
                    shortest = potPath;
                }
            }

        }

        for (int i = 0; i < potentialPaths.Length; i++) 
        { 
            if (neighbors[i] != null && potentialPaths[i] == shortest)
            {
                return neighbors[i].cell;
            }
        }

        return brain.currentPosCoords;
    }

    public void DetectTrap()
    {
        Debug.Log("TRAP DETECTED! GENERATING NEW PATH:");
        recalcPath = true;
    }

}
