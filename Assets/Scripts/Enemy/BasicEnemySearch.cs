using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class BasicEnemySearch : MonoBehaviour
{
    private BasicEnemy brain;
    private LineOfSight los;

    List<Vector2> searchableCells = new();
    [SerializeField] private int xRange = 5;
    [SerializeField] private int yRange = 5;

    List<Vector2> pathToTarg;
    Vector2 targetCell = new Vector2(-1, -1);
    bool recalcPath;
    int targetsSearched;

    private void OnEnable()
    {
        brain = GetComponent<BasicEnemy>();
        los = GetComponent<LineOfSight>();

        ClearTarget();
        searchableCells = FindSearchRange(los.facingDir);

        foreach (Vector2 c in searchableCells)
        {
            Debug.Log(c.ToString());
        }

        targetsSearched = 0;
    }

    private void Update()
    {
        if (targetCell.x < 0 || targetCell.y < 0)   //If this enemy has no current target cell
        {
            targetCell = ChooseTarget(searchableCells);
            //Debug.Log("New target cell: " + targetCell.ToString());
            recalcPath = true;
        }

        if (recalcPath) //This will be true when the enemy needs to recalculate a path to the target cell.
        {
            pathToTarg = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, targetCell);

            if (pathToTarg == null) //If not path can be found to the current goal, clear the goalCell and return.
            {
                ClearTarget();
                return;
            }

            //brain.pathPointTargetIndex = 0;
            recalcPath = false;
        }

        //brain.FollowPath(pathToTarg);   //Follow path

        if (Vector3.Distance(brain.currentPosCoords, targetCell) <= 0.05f)  //When the enemy reaches their goal cell, clear the goalCell to repeat the process.
        {
            ClearTarget();

            if (targetsSearched < 6)
            {
                targetsSearched++;
            }
            else
            {
                brain.RequestWanderState();
            }
            
        }
    }

    private List<Vector2> FindSearchRange(Direction dir)
    {
        Vector2 currentPos = brain.currentPosCoords;
        Vector2 cellToCheck = new Vector2(-1, -1);
        List<Vector2> cellsInRange = new();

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
                        cellsInRange.Add(new Vector2(cellToCheck.x, cellToCheck.y));
                    }
                }
            }
        }

        //Don't allow the enemy to search teleport points. Maybe let them in the future, this is easier for right now.
        foreach (Vector2 telePt in GameManager.Instance.teleportPointCoords)
        {
            if (cellsInRange.Contains(telePt))
            {
                cellsInRange.Remove(telePt);
            }
        }

        return cellsInRange;
    }

    private Vector2 ChooseTarget(List<Vector2> range)
    {
        //Temporary implementation to avoid exceptions
        int randIndex = -1;

        //Choose a random cell from the walkable cells pool.
        if (range.Count > 0)
        {
            randIndex = Random.Range(0, range.Count);
        }

        if (randIndex > 0)
            return range[randIndex];
        else
            return new Vector2(-1, -1); //<- Temporary as well.
    }

    private void ClearTarget()
    {
        targetCell = new Vector2(-1, -1);
    }
}
