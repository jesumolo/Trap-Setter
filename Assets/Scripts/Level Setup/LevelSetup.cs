using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey.Utils;

public class LevelSetup : MonoBehaviour
{
    public static Grid grid;
    [SerializeField] int levelNum;
    private int xMax;
    private int yMax;
    float cellSize;
    Vector3 origin;

    private void Awake()
    {
        GridSetup(levelNum);

        #region Old Grid Code

        //Wall Setup

        //Outer Walls
        /*
        for (int x = 0; x < xMax; x++)    //Top Walls
        {
            if (x != 6)
                grid.SetValue(x, xMax - 1, wallValue);
            else
                grid.SetValue(x, xMax - 1, 0);    //Leave an open space for exit
        }

        for (int x = 0; x < xMax; x++)    //Bottom Walls
        {
            if (x != 6)
                grid.SetValue(x, 0, wallValue);
            else
                grid.SetValue(x, 0, 0);    //Leave an open space for exit
        }

        for (int y = 0; y < yMax; y++)    //Left Walls
        {
            if (y != 6)
                grid.SetValue(0, y, wallValue);
            else
                grid.SetValue(0, y, 0);    //Leave an open space for exit
        }

        for (int y = 0; y < yMax; y++)    //Right Walls
        {
            if (y != 6)
                grid.SetValue(yMax - 1, y, wallValue);
            else
                grid.SetValue(yMax - 1, y, 0);    //Leave an open space for exit
        }

        //Obstacle Walls

        //Top Left
        grid.SetValue(2, 8, wallValue);
        grid.SetValue(2, 9, wallValue);
        grid.SetValue(2, 10, wallValue);
        grid.SetValue(3, 10, wallValue);
        grid.SetValue(4, 10, wallValue);
        grid.SetValue(5, 10, wallValue);
        //Top Right
        grid.SetValue(8, 10, wallValue);
        grid.SetValue(9, 10, wallValue);
        grid.SetValue(10, 10, wallValue);
        grid.SetValue(10, 9, wallValue);
        grid.SetValue(10, 8, wallValue);
        grid.SetValue(10, 7, wallValue);
        //Middle Top
        grid.SetValue(5, 7, wallValue);
        grid.SetValue(5, 8, wallValue);
        grid.SetValue(6, 8, wallValue);
        grid.SetValue(7, 8, wallValue);
        grid.SetValue(7, 7, wallValue);
        //Middle Bottom
        grid.SetValue(5, 5, wallValue);
        grid.SetValue(5, 4, wallValue);
        grid.SetValue(6, 4, wallValue);
        grid.SetValue(7, 4, wallValue);
        grid.SetValue(7, 5, wallValue);
        //Bottom Left
        grid.SetValue(2, 4, wallValue);
        grid.SetValue(2, 3, wallValue);
        grid.SetValue(2, 2, wallValue);
        grid.SetValue(3, 2, wallValue);
        grid.SetValue(4, 2, wallValue);
        //Bottom Right
        grid.SetValue(7, 2, wallValue);
        grid.SetValue(8, 2, wallValue);
        grid.SetValue(9, 2, wallValue);
        grid.SetValue(9, 3, wallValue);
        grid.SetValue(9, 4, wallValue);
        grid.SetValue(10, 4, wallValue);
        grid.SetValue(10, 2, wallValue);
        
        */
        #endregion
    }

    public void GridSetup(int levelNum)
    {
        switch (levelNum)
        {
            case 1:         //Level 1 Setup
                xMax = 13;
                yMax = 13;
                cellSize = 2f;
                origin = new Vector3(-13f, -13f);
                break;

            default:
                break;
        }

        grid = new Grid(xMax, yMax, cellSize, origin);
    }

    #region test
    //
    /*private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            grid.GetCoords(UtilsClass.GetMouseWorldPosition(), out int x, out int y);
            Debug.Log(x + ", " + y);

        }
            
    }*/
    #endregion
}
