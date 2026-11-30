using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemyWander : MonoBehaviour
{
    BasicEnemy brain;
    LineOfSight los;

    [SerializeField] Vector2 goalCell;

    //The purpose of this variable is to be used when the path to the current goal cell has less than 5 cells in it. This is because we always want the
    //intention tile display to display 5 tiles at a time. When the current path reaches 4 tiles or less, perform the following actions:
    //Choose a new goal cell and assign it to nextGoalCell
    //Find a path from goalCell to nextGoalCell.
    //In the Intention Tile Display script, begin displaying the path to the nextGoalCell one by one to create a seamless effect
    [SerializeField] Vector2 nextGoalCell;  

    List<Vector2> pathToGoal = new();
    [SerializeField] public List<Vector2> pathToNextGoal = new();
    bool goalCellActive;
    bool recalcPath;

    //ChooseGoalCell() Function
    [SerializeField] int xRange = 9;
    [SerializeField] int yRange = 9;

    private void Start()
    {
        brain = GetComponent<BasicEnemy>();
        los = GetComponent<LineOfSight>();
    }

    private void OnEnable()
    {
        ClearGoalCell(out goalCell);
        ClearGoalCell(out nextGoalCell);
    }

    //TODO: Add behavior when an enemy reaches a dead end. "Turn" to find other wander points.
    private void Update()
    {
        //OLD RECALC PATH SYSTEM
        /*if (goalCell.x < 0 || goalCell.y < 0)   //If this enemy has no current goal cell
        {
            goalCell = ChooseGoalCell(los.facingDir);
            recalcPath = true;
        }

        if (recalcPath) //This will be true when the enemy needs to recalculate a path to the goal cell.
        {
            pathToGoal = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, goalCell);

            if (pathToGoal == null) //If not path can be found to the current goal, clear the goalCell and return.
            {
                ClearGoalCell(out goalCell);
                return;
            }

            brain.pathPointTargetIndex = 0;
            brain.UpdatePath(pathToGoal);
            recalcPath = false;
        }*/

        //brain.FollowPath(pathToGoal);   //Follow path. NOW MOVED TO BRAIN SCRIPT

        //OLD RECALC PATH SYSTEM
        /*if (Vector3.Distance(brain.currentPosCoords, goalCell) <= 0.05f)  //When the enemy reaches their goal cell, clear the goalCell to repeat the process.
        {
            if (nextGoalCell.x > -1 && nextGoalCell.y > -1)
            {
                goalCell = nextGoalCell;
                ClearGoalCell(out nextGoalCell);
                pathToNextGoal.Clear();

                //Set recalc path to truen since there is a new goal cell
                recalcPath = true;
            }
            else
            {
                ClearGoalCell(out goalCell);
            }                
        }*/
    }

    Vector2 ChooseGoalCell(Direction dir)
    {
        Vector2 currentPos = brain.currentPosCoords;
        Vector2 cellToCheck = new Vector2(-1, -1);
        List<Vector2> allWalkableCells = new();

        //Make sure we round up for this value
        float dec = (float)xRange / 2;
        int halfRoundedUp = Mathf.CeilToInt(dec);

        //x = Half of xRange rounded down; x < half of xRange rounded up 
        for (int x = -(xRange / 2); x < halfRoundedUp; x++)
        {
            for (int y = 1; y <= yRange; y++)
            {
                switch (dir)
                {
                    case (Direction.Down):
                        cellToCheck = new Vector2(currentPos.x + x, currentPos.y - y);
                        break;
                    case (Direction.Up):
                        cellToCheck = new Vector2(currentPos.x + x, currentPos.y + y);
                        break;
                    case (Direction.Left):
                        cellToCheck = new Vector2(currentPos.x - y, currentPos.y + x);
                        break;
                    case (Direction.Right):
                        cellToCheck = new Vector2(currentPos.x + y, currentPos.y + x);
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

        //Temporary implementation to avoid exceptions
        int randIndex = -1;

        //Choose a random cell from the walkable cells pool.
        if (allWalkableCells.Count > 0)
        {
            randIndex = Random.Range(0, allWalkableCells.Count);
        }

        if (randIndex > 0)
            return allWalkableCells[randIndex];
        else
            return new Vector2(-1, -1); //<- Temporary as well.This makes enemies stop at a dead end.
    }

    public List<Vector2> PathExtension(Vector2 origin)
    {
        //Origin will be our "current goal cell" from which we calculate the path from

        Vector2 gc = new Vector2(-1, -1);
        while ((gc.x == origin.x && gc.y == origin.y) || (gc.x < 0 && gc.y < 0))
        {
            gc = ChooseGoalCell(los.facingDir);
        }

        List<Vector2> subpath = DjikstrasPathfinding.Instance.FindPath(origin, gc);

        if (subpath != null)
            return subpath;
        else
            return null;
    }

    public void AssignNextGoalCell()    //OLD
    {
        //Put this in a while loop so that it won't choose a cell that is less than 5 cells away
        //This makes it so that we will never have to have more than 1 "next goal cell" at a time
        // (Surely this will cause some edge cases but those can be adressed then)

        //Can we replace that 5 with it.visibleTiles?
        while ((nextGoalCell.x == goalCell.x && nextGoalCell.y == goalCell.y) || pathToNextGoal.Count < 5 || (nextGoalCell.x < 0 && nextGoalCell.y < 0))
        {
            //Assign next goal cell
            nextGoalCell = ChooseGoalCell(los.facingDir);

            //Find next path
            if (nextGoalCell.x >= 0 && nextGoalCell.y >= 0)
            {
                pathToNextGoal = DjikstrasPathfinding.Instance.FindPath(goalCell, nextGoalCell);
            }               
            else
            {
                Debug.LogWarning("Sorry, ChooseGoalCell wasn't able to find any cells to assign to nextGoalCell.");
                break;
            }               
        }        
    }

    void ClearGoalCell(out Vector2 goalCell)
    {
        goalCell = new Vector2(-1, -1); //Sentinel value. Means goal cell is empty.
    }
}
