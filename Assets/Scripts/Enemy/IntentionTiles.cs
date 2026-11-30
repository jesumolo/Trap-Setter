using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class IntentionTiles : MonoBehaviour
{
    //Best way to design this is to child this object to the move point, as that should always be the enemy's next tile

    //The point is for UpdateTiles to be called from different . All fire off when the enemy's path is updated, so that the display can stay up to date
    //On the enemy's current path for maximum accuracy. That is why the Update function will be designed that way.

    Material mat;

    BasicEnemy brain;

    public const int visibleTiles = 5;
    public Vector2[] tilePositions = new Vector2[visibleTiles];
    private bool tilesUpdated = false;

    //IN VOID START
    //Update tilePositions to the enemy's first 5 tiles it will visit

    private void Start()
    {
        brain = transform.parent.GetComponent<MovePointStoreParent>().originalParent.GetComponent<BasicEnemy>();
        mat = GetComponent<MeshRenderer>().material;
    }

    private void Update()
    {
        //UPDATE FLOW
        //If the tilePositions have been updated: Call DisplayIntentionTiles once to update the display, not every frame
        //When the enemy reaches the next tile, receieve an event from BasicEnemy that updates the tilePositions to the next 5

        if (tilesUpdated)
        {
            DisplayIntentionTiles();
            tilesUpdated = false;
        }
        
    }

    public void UpdateTiles(LinkedList<Vector2> path)
    {
        int j = 0;
        //int i2 = 1; //Iterator for nextPath index
        //List<Vector2> nextPath = new();

        LinkedListNode<Vector2> currentPathNode = path.First;
        Vector2 cpnVal = currentPathNode.Value;

        //i = 0; i < visibleTiles; i++
        for (int i = 0; i < visibleTiles; i++)
        {
            if (i < path.Count && j < tilePositions.Length)
            {
                tilePositions[j] = cpnVal;
                currentPathNode = currentPathNode.Next;
                cpnVal = currentPathNode.Value;
            }
            /*else
            {
                if (nextPath.Count <= 0)
                {
                    brain.AssignNextGoalCell();
                    nextPath = brain.nextPath;
                }

                Debug.Log("There are only" + (path.Count - startIndex) + " tiles being displayed from the original path. Displaying cells from next path.");
                tilePositions[j] = nextPath[i2];
                i2++;
            }*/

            j++;
        }

        tilesUpdated = true;
    }

    void DisplayIntentionTiles()
    {
        Color c = Color.red;
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[4 * visibleTiles];
        Vector2[] uv = new Vector2[4 * visibleTiles];
        int[] triangles = new int[6 * visibleTiles];
        Color[] colors = new Color[4 * visibleTiles];

        for (int i = 0; i < visibleTiles; i++)
        {
            if (tilePositions[i].x > -1 && tilePositions[i].y > -1)
            {
                Vector3 tileDif = tilePositions[i] - tilePositions[0];

                vertices[0 + (i * 4)] = new Vector3(-1, -1) + (tileDif * LevelSetup.grid.cellSize);
                //Debug.Log(vertices[0 + (i * 4)].ToString());
                vertices[1 + (i * 4)] = new Vector3(-1, 1) + (tileDif * LevelSetup.grid.cellSize);
                //Debug.Log(vertices[1 + (i * 4)].ToString());
                vertices[2 + (i * 4)] = new Vector3(1, 1) + (tileDif * LevelSetup.grid.cellSize);
                //Debug.Log(vertices[2 + (i * 4)].ToString());
                vertices[3 + (i * 4)] = new Vector3(1, -1) + (tileDif * LevelSetup.grid.cellSize);
                //Debug.Log(vertices[3 + (i * 4)].ToString());

                uv[0 + (i * 4)] = new Vector2(0, 0);
                uv[1 + (i * 4)] = new Vector2(0, 1);
                uv[2 + (i * 4)] = new Vector2(1, 1);
                uv[3 + (i * 4)] = new Vector2(1, 0);

                triangles[0 + (i * 6)] = 0 + (i * 4);
                triangles[1 + (i * 6)] = 1 + (i * 4);
                triangles[2 + (i * 6)] = 2 + (i * 4);

                triangles[3 + (i * 6)] = 0 + (i * 4);
                triangles[4 + (i * 6)] = 2 + (i * 4);
                triangles[5 + (i * 6)] = 3 + (i * 4);
            }

            if (i != 0)
                c.a = 0.2f;
            else
                c.a = 0.6f;

            for (int j = 0; j < 4; j++)
            {
                colors[(i * 4) + j] = c;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.colors = colors;

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
