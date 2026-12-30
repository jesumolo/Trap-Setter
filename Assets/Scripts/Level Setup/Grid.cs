using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey.Utils;

public class Grid
{
    public int w;
    public int h;
    public float cellSize;
    private Vector3 origin;
    public int[,] gridArr;
    private TextMesh[,] debugTextArr;

    //Grid constructor. Allows other scripts to create grids of any size.
    public Grid(int w, int h, float cellSize, Vector3 origin)
    {
        this.w = w;
        this.h = h;
        this.cellSize = cellSize;
        this.origin = origin;

        gridArr = new int[w, h];

        debugTextArr = new TextMesh[w, h];

        for (int x = 0; x < gridArr.GetLength(0); x++)  //cycle through first dimension of array (width)
        {
            for (int y = 0; y < gridArr.GetLength(1); y++)  //cycle through second dimension of array (height)
            {
                //debugTextArr[x, y] = UtilsClass.CreateWorldText(gridArr[x, y].ToString(), null, GetWorldPos(x, y) + new Vector3(cellSize, cellSize) * 0.5f, 10, Color.white, TextAnchor.MiddleCenter);

                //Drawing a visual gizmo to visualize grid
                Debug.DrawLine(GetWorldPos(x, y), GetWorldPos(x, y + 1), Color.white, 100f);   //Draw vertical line on the left
                Debug.DrawLine(GetWorldPos(x, y), GetWorldPos(x + 1, y), Color.white, 100f);   //Draw horizontal line on the bottom

            }
        }

        Debug.DrawLine(GetWorldPos(0, h), GetWorldPos(w, h), Color.white, 100f);   //Draw horizontal line on the top
        Debug.DrawLine(GetWorldPos(w, 0), GetWorldPos(w, h), Color.white, 100f);   //Draw horizontal line on the top

    }

    public Vector3 GetWorldPos(int x, int y)
    {
        return new Vector3(x, y) * cellSize + origin;
    }

    public void GetCoords(Vector3 worldPos, out int x, out int y)
    {
        x = Mathf.FloorToInt((worldPos - origin).x / cellSize);
        y = Mathf.FloorToInt((worldPos - origin).y / cellSize);
    }

    public void SetValue(int x, int y, int val)
    {
        //make sure values for x and y are valid before setting value
        if (x >= 0 && y >= 0 && x <= w && y <= h)
        {
            gridArr[x, y] = val;
            //debugTextArr[x, y].text = gridArr[x, y].ToString();
        } 
        //When setting a value, x-value goes from right to left, y-value goes from bottom to top. Starting at 0.
    }

    public void SetValue(Vector3 worldPos, int val)
    {
        int x, y;
        GetCoords(worldPos, out x, out y);
        SetValue(x, y, val);
    }

    public int GetValue(int x, int y)
    {
        //make sure values for x and y are valid before setting value
        if (x >= 0 && y >= 0 && x < w && y < h)
        {
            return gridArr[x, y];
        } 
        else
        {
            return default;
        }
    }

    public int GetValue(Vector3 worldPos)
    {
        int x, y;
        GetCoords(worldPos, out x, out y);
        return GetValue(x, y);
    }
}
