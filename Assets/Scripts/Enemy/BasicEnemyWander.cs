using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemyWander : MonoBehaviour
{
    BasicEnemy brain;
    LineOfSight los;

    //ChooseGoalCell() Function
    [SerializeField] int xRange = 9;
    [SerializeField] int yRange = 9;

    //Holds Up, Down, Right, Left direction vectors for reference
    List<Vector2> dirVectorRef = new List<Vector2> { Vector2.up, Vector2.down, Vector2.right, Vector2.left };

    private void Start()
    {
        brain = GetComponent<BasicEnemy>();
        los = GetComponent<LineOfSight>();
    }

    private void OnEnable()
    {

    }

    //TODO: Add behavior when an enemy reaches a dead end. "Turn" to find other wander points.
    private void Update()
    {

    }

    //Allows us to call this function without using the last 2 parameters that are only needed for recursion
    Vector2 ChooseGoalCell(Vector2 origin, Vector2 dirVector, List<Vector2> excludeCells, HashSet<Vector2> reachableCells)
    {
        return ChooseGoalCell(brain.currentPosCoords, dirVector, excludeCells, dirVectorRef, reachableCells);
    }

    //Take in the directions left to check
    Vector2 ChooseGoalCell(Vector2 origin, Vector2 dirVector, List<Vector2> excludeCells, List<Vector2> dirsToCheck, HashSet<Vector2> reachableCells)
    {
        //Base case (when dirsToCheck array is empty) return empty vector2
        if (dirsToCheck.Count <= 0)
        {
            Debug.Log("No possible goal cells found!");
            return origin;
        }

        //Vector2 currentPos = brain.currentPosCoords;
        Vector2 cellToCheck = new Vector2(-1, -1);
        List<Vector2> candidateCells = new();

        //Make sure we round up for this value
        float dec = (float)xRange / 2;
        int halfRoundedUp = Mathf.CeilToInt(dec);

        #region Gather all walkable cells in given direction
        //x = Half of xRange rounded down; x < half of xRange rounded up 
        for (int x = -(xRange / 2); x < halfRoundedUp; x++)
        {
            for (int y = 1; y <= yRange; y++)
            {
                switch (dirVector)
                {
                    case Vector2 v when v.Equals(Vector2.down):
                        cellToCheck = new Vector2(origin.x + x, origin.y - y);
                        break;
                    case Vector2 v when v.Equals(Vector2.up):
                        cellToCheck = new Vector2(origin.x + x, origin.y + y);
                        break;
                    case Vector2 v when v.Equals(Vector2.left):
                        cellToCheck = new Vector2(origin.x - y, origin.y + x);
                        break;
                    case Vector2 v when v.Equals(Vector2.right):
                        cellToCheck = new Vector2(origin.x + y, origin.y + x);
                        break;
                    default:
                        break;
                }

                //Check if the current cell can have a viable path to it
                if (reachableCells.Contains(cellToCheck))
                {
                    candidateCells.Add(new Vector2(cellToCheck.x, cellToCheck.y));
                }
            }
        }

        //Don't allow the enemy to explore teleport points. Maybe let them in the future, this is easier for right now.
        foreach (Vector2 telePt in GameManager.Instance.teleportPointCoords)
        {
            if (candidateCells.Contains(telePt))
            {
                candidateCells.Remove(telePt);
            }
        }

        //If we pass in an exclude list, don't select those as valid goals
        if (excludeCells != null)
        {
            foreach (Vector2 c in excludeCells)
            {
                if (candidateCells.Contains(c))
                {
                    candidateCells.Remove(c);
                }
            }
        }

        #endregion

        //Temporary implementation to avoid exceptions
        int randIndex = -1;

        //Choose a random cell from the walkable cells pool.
        if (candidateCells.Count > 0)
        {
            randIndex = Random.Range(0, candidateCells.Count);
        }

        //If a valid goal cell was chosen, return it.
        if (randIndex >= 0)
            return candidateCells[randIndex];
        else
        {
            //Otherwise, check other available directions

            //First, we remove the direction we just checked from the dirsToCheck array
            dirsToCheck.Remove(dirVector);

            //Then we choose the next direction to check (Always choose sides before checking directly behind.)
            Vector2 nextDir = new();
            switch (dirVector)
            {
                case Vector2 v when v.Equals(Vector2.down):
                    nextDir = Vector2.left;
                    break;
                case Vector2 v when v.Equals(Vector2.up):
                    nextDir = Vector2.right;
                    break;
                case Vector2 v when v.Equals(Vector2.left):
                    nextDir = Vector2.up;
                    break;
                case Vector2 v when v.Equals(Vector2.right):
                    nextDir = Vector2.down;
                    break;
                default:
                    break;
            }

            //Recursively call the function with the new direction, and pass in the modified dirsToCheckArray
            Debug.Log("No goal cells found in " + dirVector.ToString() + "direction. Now checking " + nextDir.ToString());
            return ChooseGoalCell(origin, nextDir, excludeCells, dirsToCheck, reachableCells);
        }
    }

    public List<Vector2> PathExtension(Vector2 origin, Vector2 dirVector)
    {
        //Origin will be our "current goal cell" from which we calculate the path from

        Vector2 gc = new Vector2(-1, -1);
        List<Vector2> subpath = null;
        List<Vector2> subpathBackup = null;

        List<Vector2> excludeList = new();
        excludeList.Add(origin);

        //Get all the cells that the enemy can find a viable path to
        HashSet<Vector2> reachableCells = GetReachableCells(origin);

        for (int i = 0; i < 10; i++)
        {
            gc = ChooseGoalCell(origin, dirVector, excludeList, reachableCells);

            if (gc.Equals(origin))
            {
                //Temporary. Breaks loop if no goal can be found.
                break;
            }

            subpath = DjikstrasPathfinding.Instance.FindPath(origin, gc);

            if (subpath == null)
            {
                //If no path can be found, break loop
                break;
            }

            //If the subpath contains the origin cell, remove it so it won't repeat in the fullPath.
            if (subpath[0] == origin)
            {
                subpath.RemoveAt(0);
            }

            Vector2 nextDirVector = subpath[0] - origin;
            if (nextDirVector == -dirVector)
            {
                //Save the path where the enemy turns around, in case the other attemps cannot find a path where they don't.
                subpathBackup = subpath;
                excludeList.Add(gc);
                continue;
            }

            return subpath;
        }

        Debug.Log("Returning subpath backup.");
        Debug.Log("Number of cells tried: " + excludeList.Count);
        foreach (Vector2 c in excludeList)
        {
            Debug.Log(c.ToString());
        }
        Debug.Log("Goal Cell chosen: " + gc);
        return subpathBackup;
    }

    private HashSet<Vector2> GetReachableCells(Vector2 origin)
    {
        HashSet<Vector2> reachableCells = new();
        Queue<Vector2> q = new();
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        reachableCells.Add(origin);
        q.Enqueue(origin);

        //This loop does a BFS flood fill to find all the cells that can be reached through a viable path from the origin
        while (q.Count > 0)
        {
            Vector2 curr = q.Dequeue();

            foreach (Vector2 dir in dirs)
            {
                Vector2 next = curr + dir;

                //If the next coordinates do not exist in grid, check next direction
                if (next.x < 0 || next.y < 0 || next.x >= LevelSetup.grid.w || next.y >= LevelSetup.grid.h)
                {
                    continue;
                }

                //If the next cell is not walkable at all, check next direction
                if (LevelSetup.grid.GetValue((int)next.x, (int)next.y) != 0)
                {
                    continue;
                }

                //Skip cells already visited
                if (reachableCells.Contains(next))
                {
                    continue;
                }

                //If BFS can reach the next cell, it means that it did not run into a wall while trying to reach it
                //This means it is a cell that should have a viable path to it. Add to Hash Set.
                reachableCells.Add(next);
                q.Enqueue(next);
            }
        }

        return reachableCells;
    }
    
    void ClearGoalCell(out Vector2 goalCell)
    {
        goalCell = new Vector2(-1, -1); //Sentinel value. Means goal cell is empty.
    }
}
