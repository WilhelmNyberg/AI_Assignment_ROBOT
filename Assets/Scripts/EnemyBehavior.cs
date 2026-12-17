using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    GameObject player;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Start()
    {
        controller.InitializeController();

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(player.transform.position);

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
            controller.SetMoveBuffer(GetPath(player.transform.position));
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

        return path;
    }

    class Node
    {
        public Vector2Int node;
        public Node parent;

        public Node(Vector2Int node, Node parent)
        {
            this.node = node;
            this.parent = parent;
        }
        public string ToString()
        {
            return $"{node.ToString()}, {parent.node.ToString()}";
        }
    }

    List<Vector2Int> BFSPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);

        Queue<Node> unvisitedNodes = new();
        List<Node> visitedNodes = new();

        List<Vector2Int> visitedNodesAsVector = new();

        Node rootNode = new Node(start, null);

        unvisitedNodes.Enqueue(rootNode);
        while (unvisitedNodes.Count > 0)
        {
            Node node = unvisitedNodes.Dequeue();
            visitedNodes.Add(node);

            List<Vector2Int> neighbors = controller.GetNeighbors(node.node);

            foreach (Vector2Int neighbor in neighbors)
            {
                if(visitedNodesAsVector.Contains(neighbor)) continue;
                if(neighbor == goal)
                {
                    path = AddToPath(node);
                    path.Add(neighbor);
                    unvisitedNodes.Clear();
                    path.RemoveAt(path.Count - 1);
                    return path;
                }
                unvisitedNodes.Enqueue(new Node(neighbor, node));
                visitedNodesAsVector.Add(neighbor);
                Debug.Log(unvisitedNodes);
            }
        }

        return path;
    }

    List<Vector2Int> AddToPath(Node node)
    {
        List<Vector2Int> path = (node.parent != null) ? AddToPath(node.parent) : new();
        path.Add(node.node);
        Debug.Log("Path List:");
        foreach (Vector2Int neighbor in path)
        {
            Debug.Log(neighbor.ToString());
        }
        Debug.Log("");
        return path;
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
