using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemyWander : MonoBehaviour
{
    BasicEnemy brain;
    LineOfSight los;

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

    }

    //TODO: Add behavior when an enemy reaches a dead end. "Turn" to find other wander points.
    private void Update()
    {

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
}
