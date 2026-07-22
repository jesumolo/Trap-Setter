using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEditor.PlayerSettings;

public class TempWall : MonoBehaviour
{
    Tilemap tm;
    [SerializeField] TileBase wallTile;
    int WALLVALUE = 111;

    float destroyTimer;
    float destroyTime = 5f;

    private void Start()
    {
        tm = GameObject.FindGameObjectWithTag("WallTilemap").GetComponent<Tilemap>();
        BuildTempWall(transform.position);
        destroyTimer = 0f;
    }

    private void Update()
    {
        destroyTimer += Time.deltaTime;

        if (destroyTimer > destroyTime)
        {
            tm.SetTile(tm.WorldToCell(transform.position), null);
            LevelSetup.grid.SetValue(transform.position, 0);
            Destroy(gameObject);
        }
    }

    public void BuildTempWall(Vector2 pos)
    {
        Vector3Int tmCellPos = tm.WorldToCell(pos);

        tm.SetTile(tmCellPos, wallTile);
        LevelSetup.grid.SetValue(pos, WALLVALUE);
    }
}
