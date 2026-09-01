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
    }

    public void GridSetup(int levelNum)
    {
        switch (levelNum)
        {
            case 0:         //Test Level Setup
                xMax = 13;
                yMax = 13;
                cellSize = 2f;
                origin = new Vector3(-13f, -13f);
                break;
            case 1:         //Level 1 Setup
                xMax = 19;
                yMax = 13;
                cellSize = 2f;
                origin = new Vector3(-19f, -13f);
                break;
            case 2:     
                xMax = 25;
                yMax = 15;
                cellSize = 2f;
                origin = new Vector3(-25f, -15f);
                break;
            case 3:
                xMax = 17;
                yMax = 15;
                cellSize = 2f;
                origin = new Vector3(-17f, -15f);
                break;
            case 4:
                xMax = 17;
                yMax = 24;
                cellSize = 2f;
                origin = new Vector3(-17f, -15f);
                break;
            case 5:
                xMax = 26;
                yMax = 15;
                cellSize = 2f;
                origin = new Vector3(-25f, -15f);
                break;
            default:
                break;
        }

        grid = new Grid(xMax, yMax, cellSize, origin);
    }
}
