using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEditor.PlayerSettings;

public class WallObj : MonoBehaviour
{
    Tilemap tm;
    [SerializeField] TileBase wallTile;
    int WALLVALUE = 111;

    [SerializeField] bool destructible;
    float destroyTimer;
    float destroyTime = 5f;

    private void Start()
    {
        tm = GameObject.FindGameObjectWithTag("WallTilemap").GetComponent<Tilemap>();
        BuildWall(transform.position);
        destroyTimer = 0f;
    }

    private void Update()
    {
        if (destructible)   //If this is a temporary wall or not
        {
            destroyTimer += Time.deltaTime;

            if (destroyTimer > destroyTime)
            {
                tm.SetTile(tm.WorldToCell(transform.position), null);
                LevelSetup.grid.SetValue(transform.position, 0);
                Destroy(gameObject);
            }
        }        
    }

    public void BuildWall(Vector2 pos)
    {
        Vector3Int tmCellPos = tm.WorldToCell(pos);

        tm.SetTile(tmCellPos, wallTile);
        LevelSetup.grid.SetValue(pos, WALLVALUE);
    }
}
