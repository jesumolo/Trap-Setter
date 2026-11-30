using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyChaseV3 : MonoBehaviour
{
    BasicEnemy brain;

    Vector2 playerPos;
    List<Vector2> pathToPlayer = new();
    bool recalcPath;

    private void OnEnable()
    {
        brain = GetComponent<BasicEnemy>();

        LevelSetup.grid.GetCoords(PlayerMovement.player.transform.position, out int playerPosX, out int playerPosY);
        playerPos = new Vector2(playerPosX, playerPosY);
        recalcPath = true;
    }

    private void Update()
    {
        if (recalcPath) //This will be true when the enemy needs to recalculate a path to the goal cell.
        {
            pathToPlayer = DjikstrasPathfinding.Instance.FindPath(brain.currentPosCoords, playerPos);

            /*if (pathToGoal == null)                                   //What should we do if there is no path found during chase state?
            {
                ClearGoalCell();
                return;
            }*/

            //If the path contains the enemy's current position, remove it so they wont backtrack.
            if (pathToPlayer.Contains(brain.currentPosCoords))
            {
                pathToPlayer.Remove(brain.currentPosCoords);
            }

            brain.pathPointTargetIndex = 0;
            recalcPath = false;
        }

        //brain.FollowPath(pathToPlayer);   //Follow path

        if (Vector3.Distance(brain.currentPosCoords, playerPos) <= 0.05f)  //When the enemy reaches their goal cell, clear the goalCell to repeat the process.
        {
            brain.RequestSearchState();
        }
    }
}
