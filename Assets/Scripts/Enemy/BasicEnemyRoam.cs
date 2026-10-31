using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using static CodeMonkey.Utils.World_Mesh;
using static System.Net.WebRequestMethods;

public class BasicEnemyRoam : MonoBehaviour
{
    //OLD SCRIPT

    //References
    /*[SerializeField] BasicEnemy brain;
    float speed;
    Transform movePoint;

    //Important Variables
    [SerializeField] public List<Vector2> roamPathPoints = new();   //Holds the patrol path of the enemy. Defined in inspector.
    List<Vector2?> pathToTarget = new();    //Holds the path found from the enemy's current position to the target point, using Dijkstras.
    Vector2 targetPoint;    //Current target point.
    public int currentTargetIndex;  //Current target point's index in the roamPathPoints list.

    //Recalculate Path?
    bool recalcPath = false;

    private void OnEnable()
    {
        //Get components from Brain script
        speed = brain.speed;
        movePoint = brain.movePoint;
        currentTargetIndex = brain.firstRoamTargetIndex;

        //Generate initial path
        recalcPath = true;
    }

    private void Update()
    {
        //Check if a path to the goal cell needs to be calculated at the beginning of Update()
        if (recalcPath)
        {
            //Calculate path to goal cell (targetPoint) and store in pathToTarget
            targetPoint = roamPathPoints[currentTargetIndex];
            pathToTarget = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, targetPoint);

            if (pathToTarget == null)   //This is meant to find a new goal cell if the current one is unreachable.
            {
                roamPathPoints[currentTargetIndex] = FindNewGoalCell();
                return;
            }

            //If the path includes any teleport points, remove them from the path
            foreach (Vector2 telePt in GameManager.Instance.teleportPointCoords)
            {
                if (pathToTarget.Contains(telePt))
                {
                    pathToTarget.Remove(telePt);
                }
            }

            brain.pathPointTargetIndex = 0;
            recalcPath = false;
        }

        brain.FollowPath(pathToTarget); //Follows path to target point

        Vector2 tpCoords = LevelSetup.grid.GetWorldPos((int)targetPoint.x, (int)targetPoint.y);
        Vector2 tpWorldPos = new Vector2(tpCoords.x + LevelSetup.grid.cellSize / 2, tpCoords.y + LevelSetup.grid.cellSize / 2);

        //If the enemy reaches their goal cell, do the following:
        if (Vector3.Distance(transform.position, tpWorldPos) <= 0.05f)
        {
            //UI
            if (brain.showEmote)
            {
                brain.ShowHideEmote(false);
            }

            if (currentTargetIndex < roamPathPoints.Count - 1)  //If already reached target point, change target point to next point in path
            {
                currentTargetIndex++;
                recalcPath = true;

            } else
            {                               //If there is no next point, loop the path
                currentTargetIndex = 1;
                recalcPath = true;
            }            
        }

    }

    //This function is a work in progress. It is meant to find a new goal cell if the current goal cell in the roam path is unreachable.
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
                //Return nearest walkable cell to original goal cell
                return neighbors[i].cell;
            }
        }

        //If the above did not return, just return the enemy's current coordinates
        return brain.currentPosCoords;
    }*/
}
