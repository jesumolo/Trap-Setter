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
    Vector2 ChooseGoalCell(Vector2 origin, Vector2 dirVector, List<Vector2> excludeCells)
    {
        return ChooseGoalCell(brain.currentPosCoords, dirVector, excludeCells, dirVectorRef);
    }

    //Take in the directions left to check
    Vector2 ChooseGoalCell(Vector2 origin, Vector2 dirVector, List<Vector2> excludeCells, List<Vector2> dirsToCheck)
    {
        //Base case (when dirsToCheck array is empty) return empty vector2
        if (dirsToCheck.Count <= 0)
        {
            Debug.Log("No possible goal cells found!");
            return new Vector2(-1, -1);
        }

        //Vector2 currentPos = brain.currentPosCoords;
        Vector2 cellToCheck = new Vector2(-1, -1);
        List<Vector2> allWalkableCells = new();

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

                //Check if the current cell exists in the grid
                if (cellToCheck.x >= 0 && cellToCheck.y >= 0 && cellToCheck.x < LevelSetup.grid.w && cellToCheck.y < LevelSetup.grid.h)
                {
                    //If it is in the grid, check if it is walkable
                    if (LevelSetup.grid.GetValue((int)cellToCheck.x, (int)cellToCheck.y) == 0)
                    {
                        //If it is walkable, add to walkable cells
                        allWalkableCells.Add(new Vector2(cellToCheck.x, cellToCheck.y));
                    }
                }
            }
        }

        //Don't allow the enemy to explore teleport points. Maybe let them in the future, this is easier for right now.
        foreach (Vector2 telePt in GameManager.Instance.teleportPointCoords)
        {
            if (allWalkableCells.Contains(telePt))
            {
                allWalkableCells.Remove(telePt);
            }
        }

        //If we pass in an exclude list, don't select those as valid goals
        if (excludeCells != null)
        {
            foreach (Vector2 c in excludeCells)
            {
                if (allWalkableCells.Contains(c))
                {
                    allWalkableCells.Remove(c);
                }
            }
        }

        #endregion

        //Temporary implementation to avoid exceptions
        int randIndex = -1;

        //Choose a random cell from the walkable cells pool.
        if (allWalkableCells.Count > 0)
        {
            randIndex = Random.Range(0, allWalkableCells.Count);
        }

        //If a valid goal cell was chosen, return it.
        if (randIndex >= 0)
            return allWalkableCells[randIndex];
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
            return ChooseGoalCell(origin, nextDir, excludeCells, dirsToCheck);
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

        for (int i = 0; i < 10; i++)
        {
            gc = ChooseGoalCell(origin, dirVector, excludeList);

            if (gc.x < 0 && gc.y < 0)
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

    void ClearGoalCell(out Vector2 goalCell)
    {
        goalCell = new Vector2(-1, -1); //Sentinel value. Means goal cell is empty.
    }
}
