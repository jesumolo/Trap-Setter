//using CodeMonkey.Utils;
//using Packages.Rider.Editor.UnitTesting;
using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;
//using static UnityEngine.RuleTile.TilingRuleOutput;

public class DjikstrasPathfinding : MonoBehaviour
{
    public static DjikstrasPathfinding Instance;

    //[SerializeField] private LevelSetup level;
    //public Grid LevelSetup.grid;
    private int xGridPos;
    private int yGridPos;
    private Vector2 startCell;

    [SerializeField] private Dictionary<Vector2?, CellNode> finalCellNodes;
    [SerializeField] private List<CellNode> openNodes;
    [SerializeField] private List<CellNode> closedNodes;
    [SerializeField] private List<CellNode> interestNodes;

    //test
    //CellNode testNode = new CellNode(new Vector2Int(6, 8));
    //CellNode[] testArr = new CellNode[4];

    private void Awake()
    {
        Instance = this;
    }

    void Start()            //test
    {
        //levelGrid = LevelSetup.grid;
        #region test
        /*<Vector2?> testPath = FindPath(new Vector2(9, 9), new Vector2(1, 7));

        foreach (Vector2? i in testPath)
        {
            Debug.Log(i);
        }*/
        #endregion test
    }         

    private void Update()   //test
    {
        #region test

        #endregion test
    }

    public List<Vector2?> FindPath(Vector2 startCell, Vector2 goalCell)
    {

        finalCellNodes = new Dictionary<Vector2?, CellNode>();
        openNodes = new List<CellNode>();
        closedNodes = new List<CellNode>();
        interestNodes = new List<CellNode>();

        if (openNodes.Count <= 0 && closedNodes.Count <= 0)  //Add first node
        {
            CellNode currentNode = new CellNode(startCell);
            openNodes.Add(currentNode);
            currentNode.gCost = 0;
            finalCellNodes.Add(startCell, currentNode);
            openNodes.Remove(currentNode);
            closedNodes.Add(currentNode);
            interestNodes.Add(currentNode);
            CellNode[] neighbors = CheckNeighbors(currentNode);

            foreach (CellNode neighbor in neighbors)
            {
                if (neighbor != null)
                {
                    openNodes.Add(neighbor);
                }
            }
        }

        //First iteration
        if (openNodes.Count > 0)
        {
            CellNode cameFromNode = finalCellNodes[startCell];   //Accessing the previous node before the current one.

            foreach (CellNode currentNode in openNodes)
            {
                currentNode.gCost = cameFromNode.gCost + 10;    //sets gCost to 10 + came from node cost
                currentNode.parentCell = cameFromNode.cell;     //sets parent node to potential origin node with the lowest cost
                finalCellNodes.Add(currentNode.cell, currentNode);
            }
            interestNodes.Remove(cameFromNode);     //Remove previous node(s) from interest list
         
        }

        CellNode goalNodeRef = null;
        //Iterate until openNodes is empty (All nodes have been explored)
        while (openNodes.Count > 0)
        {
            interestNodes.Clear();
            //Find smallest gCost node to add to interest node list after assigning gCost and parent
            int smallestCellCost = int.MaxValue;
            for (int i = 0; i < openNodes.Count; i++)   //Find smallest value in list
            {
                if (openNodes[i].gCost < smallestCellCost)
                {
                    smallestCellCost = openNodes[i].gCost;
                }

            }

            foreach (CellNode i in openNodes)
            {
                if (i.gCost <= smallestCellCost)
                {
                    interestNodes.Add(i);
                }
            }

            //Once we have the nodes we want to check in the interest list, we can now check each one's neighbors.

            if (interestNodes.Count > 0)
            {
                foreach (CellNode currentNode in interestNodes)
                {
                    openNodes.Remove(currentNode);
                    closedNodes.Add(currentNode);
                    CellNode[] neighbors = CheckNeighbors(currentNode);

                    //Now we must check the neighbors of each neighbor, to see if any have a non-max value g cost, and find the smallest to become its parent node
                    foreach (CellNode neighbor in neighbors)
                    {
                        if (neighbor != null)
                        {
                            if (neighbor.gCost == int.MaxValue)  //If the neighbor has NO gCost (If the neighbor already has a gCost, it's already been explored)
                            {
                                CellNode[] neighborsOfNeighbors = CheckNeighbors(neighbor);
                                Dictionary<Vector2, int> potentialParentCosts = new();
                                potentialParentCosts.Clear();

                                foreach (CellNode neighborCell2 in neighborsOfNeighbors)
                                {
                                    if (neighborCell2 != null)
                                    {
                                        if (neighborCell2.gCost < int.MaxValue) //if neighbor of neighbor has a g cost, it is a potential parent node
                                        {
                                            int pathCost = 0;
                                            CellNode pathOrigin = neighborCell2;
                                            pathCost += pathOrigin.gCost;

                                            while (pathOrigin.parentCell != null)
                                            {
                                                CellNode findParent = finalCellNodes[pathOrigin.parentCell];
                                                findParent.gCost += pathCost;
                                                pathOrigin = finalCellNodes[findParent.cell];   //Finds all the potential paths to the current neighbor
                                            }

                                            if (pathOrigin.parentCell == null)
                                            {
                                                potentialParentCosts.Add(neighborCell2.cell, pathCost);
                                            }

                                        }
                                    }

                                }       //At the end of this loop, we should have all the potential parent cells

                                //Now we find the smallest value in the potential parent costs dictionary

                                int cheapestPath = int.MaxValue;
                                foreach (var path in potentialParentCosts)
                                {
                                    if (path.Value < cheapestPath)
                                    {
                                        cheapestPath = path.Value;
                                        neighbor.parentCell = path.Key;
                                    }
                                }                 //Assign node with cheapest path as parent node

                                if (neighbor.parentCell != null)
                                {
                                    neighbor.gCost = cheapestPath + 10;
                                    finalCellNodes.Add(neighbor.cell, neighbor);
                                    openNodes.Add(neighbor);
                                }
                                //Assign gCost and add to openNodes
                                //Debug.Log("Cell: (" + neighbor.cell.x + ", " + neighbor.cell.y + ") - G Cost: " + neighbor.gCost);
                            }
                        }                      
                    }
                }
            }

            if (finalCellNodes.ContainsKey(goalCell))
            {
                goalNodeRef = finalCellNodes[goalCell];
                break;          //Break the loop if the goalNode is in finalCellNodes
            }
        }

        //Get final path
        if (goalNodeRef != null)
        {
            List<Vector2?> finalPath = new List<Vector2?>();
            finalPath.Add(goalCell);
            Vector2? parent = finalCellNodes[goalCell].parentCell;

            while (!finalPath.Contains(startCell))
            {
                finalPath.Add(parent);
                parent = finalCellNodes[parent].parentCell;
            }

            finalPath.Reverse();    //puts path in the right order
            return finalPath;
        } else
        {
            //Debug.Log("No path found.");
            return null;            //if a path is not found, return null
        }
    }

    public CellNode[] CheckNeighbors(CellNode c)
    {
        CellNode topNeighbor = null;
        CellNode bottomNeighbor = null;
        CellNode leftNeighbor = null;
        CellNode rightNeighbor = null;

        Vector2 topNeighborCell = new Vector2(c.cell.x, c.cell.y + 1);
        Vector2 bottomNeighborCell = new Vector2(c.cell.x, c.cell.y - 1);
        Vector2 leftNeighborCell = new Vector2(c.cell.x - 1, c.cell.y);
        Vector2 rightNeighborCell = new Vector2(c.cell.x + 1, c.cell.y);

        #region Find Neighbors

        //Top Neighbor
        if (topNeighborCell.x < LevelSetup.grid.w && topNeighborCell.x >= 0 && topNeighborCell.y < LevelSetup.grid.h && topNeighborCell.y >= 0 && LevelSetup.grid.GetValue((int)topNeighborCell.x, (int)topNeighborCell.y) == 0) //Checking if top neighbor exists in grid and is walkable
        {
            if (finalCellNodes.ContainsKey(topNeighborCell))
                topNeighbor = finalCellNodes[topNeighborCell];
            else
                topNeighbor = new CellNode(topNeighborCell);         
        }
        //Bottom Neighbor
        if (bottomNeighborCell.x < LevelSetup.grid.w && bottomNeighborCell.x >= 0 && bottomNeighborCell.y < LevelSetup.grid.h && bottomNeighborCell.y >= 0 && LevelSetup.grid.GetValue((int)bottomNeighborCell.x, (int)bottomNeighborCell.y) == 0) //Checking if bottom neighbor exists in grid and is walkable
        {
            if (finalCellNodes.ContainsKey(bottomNeighborCell))
                bottomNeighbor = finalCellNodes[bottomNeighborCell];
            else
                bottomNeighbor = new CellNode(bottomNeighborCell);
        }
        //Left Neighbor
        if (leftNeighborCell.x < LevelSetup.grid.w && leftNeighborCell.x >= 0 && leftNeighborCell.y < LevelSetup.grid.h && leftNeighborCell.y >= 0 && LevelSetup.grid.GetValue((int)leftNeighborCell.x, (int)leftNeighborCell.y) == 0) //Checking if left neighbor exists in grid and is walkable
        {
            if (finalCellNodes.ContainsKey(leftNeighborCell))
                leftNeighbor = finalCellNodes[leftNeighborCell];
            else
                leftNeighbor = new CellNode(leftNeighborCell);
        }
        //Right Neighbor
        if (rightNeighborCell.x < LevelSetup.grid.w && rightNeighborCell.x >= 0 && rightNeighborCell.y < LevelSetup.grid.h && rightNeighborCell.y >= 0 && LevelSetup.grid.GetValue((int)rightNeighborCell.x, (int)rightNeighborCell.y) == 0) //Checking if right neighbor exists in grid and is walkable
        {
            if (finalCellNodes.ContainsKey(rightNeighborCell))
                rightNeighbor = finalCellNodes[rightNeighborCell];
            else
                rightNeighbor = new CellNode(rightNeighborCell);
        }

        #endregion

        CellNode[] neighbors = new CellNode[4] { topNeighbor, bottomNeighbor, leftNeighbor, rightNeighbor };

        return neighbors;
    }

    public class CellNode 
    {
        public Vector2 cell;
        public int gCost = int.MaxValue;
        public Vector2? parentCell = null;

        public CellNode(Vector2 cell)
        {
            this.cell = cell;
        }
    }

}
