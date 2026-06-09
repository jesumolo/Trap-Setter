using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Wall : MonoBehaviour
{
    Grid levelGrid;
    Tilemap tm;
    int WALLVALUE = 111;

    private void Start()
    {
        tm = GetComponent<Tilemap>();

        BoundsInt bounds = tm.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (tm.HasTile(pos))
            {
                Vector3 worldPos = tm.GetCellCenterWorld(pos);
                LevelSetup.grid.SetValue(worldPos, WALLVALUE);
            }
        }
     
    }

    private void Update()
    {
        //levelGrid.GetCoords(transform.position, out posCoordsX, out posCoordsY);
        //posCoords = new Vector2Int(posCoordsX, posCoordsY);

        //levelGrid.SetValue(transform.position, WALLVALUE);
    }
}
