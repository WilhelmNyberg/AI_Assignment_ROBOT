using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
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
        public int GetG(Vector2Int start) =>
            Mathf.Abs(Mathf.RoundToInt((node - start).magnitude * 10));
        public int GetH(Vector2Int goal) =>
            Mathf.Abs(Mathf.RoundToInt((node - goal).magnitude * 10));
        public int GetF(Vector2Int start, Vector2Int goal) =>
            GetH(goal) + GetG(goal);
    }

    List<Vector2Int> BFSPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);

        if (start == goal || controller.GetNeighbors(start).Contains(goal)) return path;

        Queue<Node> unvisitedNodes = new();

        List<Vector2Int> visitedNodes = new();
        visitedNodes.Add(start);

        Node rootNode = new Node(start, null);

        unvisitedNodes.Enqueue(rootNode);
        while (unvisitedNodes.Count > 0)
        {
            Node node = unvisitedNodes.Dequeue();

            List<Vector2Int> neighbors = controller.GetNeighbors(node.node);

            foreach (Vector2Int neighbor in neighbors)
            {
                if(visitedNodes.Contains(neighbor)) continue;
                if(neighbor == goal)
                {
                    path = AddToPath(node);
                    path.Add(neighbor);
                    unvisitedNodes.Clear();
                    return path;
                }
                unvisitedNodes.Enqueue(new Node(neighbor, node));
                visitedNodes.Add(neighbor);
            }
        }

        return path;
    }

    List<Vector2Int> AddToPath(Node node)
    {
        List<Vector2Int> path = (node.parent != null) ? AddToPath(node.parent) : new();
        Debug.Log(node.node);
        path.Add(node.node);
        return path;
    }


    List<Vector2Int> AStar(Vector3 aGoal)
    {
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);

        Vector2Int goal = controller.GetPosition(aGoal);

        Node startNode = new(start, null);
        List<Node> inActiveNodes = new();
        inActiveNodes.Add(startNode);

        List<Vector2Int> visitedNodes = new();
        visitedNodes.Add(start);

        Node CurrentNode = startNode;

        while (inActiveNodes.Count > 0) 
        {
            Node loopNode = CurrentNode;
            if (inActiveNodes.Contains(loopNode)) inActiveNodes.Remove(loopNode);

            List<Vector2Int> neighbors = controller.GetNeighbors(loopNode.node);

            foreach (Vector2Int neighbor in neighbors)
            {
                if (visitedNodes.Contains(neighbor)) continue;

                if(neighbor == goal)
                {
                    path = AddToPath(loopNode);
                    path.Add(neighbor);
                    return path;
                }

                Node thisNode = new(neighbor, loopNode);
                visitedNodes.Add(neighbor);
                

                if (thisNode.GetF(start, goal) < CurrentNode.GetF(start, goal) ||
                    thisNode.GetF(start, goal) == CurrentNode.GetF(start, goal) && thisNode.GetH(goal) < CurrentNode.GetH(goal)
                    )
                {
                    CurrentNode = thisNode;
                }
                else
                {
                    inActiveNodes.Add(thisNode);
                }
            }
            if (loopNode == CurrentNode) break;
        }

        return null;
    }
}
