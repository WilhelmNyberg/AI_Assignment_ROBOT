using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(new Vector3(14, 0, -14));

        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        // Maybe update your statemachine here? ;)
        if (controller.moveBuffer.Count == 0)
        {
            controller.SetMoveBuffer(GetPath(new Vector3(14, 0, -14)));
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    
    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path;
        path = BFSPath(aGoal);
        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)
        return path;
    }

    struct Node
    {
        public Vector2Int parent;
        public Vector2Int child;
    }

    List<Vector2Int> BFSPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);

        Vector2Int goal = controller.GetPosition(aGoal);

        Queue<Node> unvisitedNodes = new();
        List<Node> visitedNodes = new();


        if (visitNode(start, path, goal, visitedNodes, unvisitedNodes)) return path;
        else return null;
    }
    bool visitNode(Vector2Int node, List<Vector2Int> path, Vector2Int goal, List<Node> visitedNodes, Queue<Node> unvisitedNodes)
    {
        List<Vector2Int> neighbors = controller.GetNeighbors(node);
        

        for (int i = 0; i > neighbors.Count; i++) 
        { 
            if (visitedNodes[i].child == neighbors[i]) continue;
            if(goal == neighbors[i])
            {
                path.Add(neighbors[i]);
                return true;
            }
            Node newNode = new Node();
            newNode.parent = node;
            newNode.child = neighbors[i];
            unvisitedNodes.Enqueue(newNode);
        }

        Node nextNode = unvisitedNodes.Dequeue();
        visitedNodes.Add(nextNode);
        bool foundPath = visitNode(nextNode.child, path, goal, visitedNodes, unvisitedNodes);

        return true;
    }

    List<Vector2Int> AStar(Vector3 aGoal)
    {
        List<Node> path = new();

        Vector2Int start = controller.GetPosition(transform.position);

        Vector2Int goal = controller.GetPosition(aGoal);

        List<List<Vector2Int>> backupPaths = new();

        List<Vector2Int> neighbors = controller.GetNeighbors(start);
        List<Node> nodes = new();

        

        int gCost = 0; //How far away a node is from the start node
        int hCost = 0; //How far away a node is from the end node
        int fCost = gCost + hCost;
        return null;
    }
}
