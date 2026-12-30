using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyChaseV3 : MonoBehaviour
{
    BasicEnemy brain;

    Vector2 goalCell;

    private void Start()
    {
        brain = GetComponent<BasicEnemy>();
    }

    private void Update()
    {
        if (goalCell != null)
        {
            if (Vector3.Distance(brain.currentPosCoords, goalCell) <= 0.05f)
            {
                brain.RequestWanderState();
            }
        }
    }

    Vector2 ChooseGoalCell(Vector2 origin, Vector2 dirVector)
    {
        goalCell = origin;

        while (LevelSetup.grid.GetValue((int)goalCell.x, (int)goalCell.y) == 0)
        {
            goalCell += dirVector;
        }

        goalCell -= dirVector;

        return goalCell;
    }

    public List<Vector2> PathExtension(Vector2 origin, Vector2 dirVector)
    {
        Vector2 goalCell = ChooseGoalCell(origin, dirVector);
        Debug.Log("Chase state Goal Cell: " + goalCell.ToString());
        List<Vector2> subpath = DjikstrasPathfinding.Instance.FindPath(origin, goalCell);

        //If the subpath contains the origin cell, remove it so it won't repeat in the fullPath.
        if (subpath[0] == origin)
        {
            subpath.RemoveAt(0);
        }

        return subpath;
    }

}
