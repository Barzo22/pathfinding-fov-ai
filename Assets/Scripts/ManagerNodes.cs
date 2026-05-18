using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public static class ManagerNodes
{
    static List<Node> _totalNodes = new List<Node>();
    public static List<Node> AllNodes => _totalNodes;

    public static void Subscribe(Node node)
    {
        if (_totalNodes.Contains(node)) return;

        _totalNodes.Add(node);
    }

    public static void Unsubscribe(Node node)
    {
        if (!_totalNodes.Contains(node)) return;

        _totalNodes.Remove(node);
    }

    public static Node GetNode(Vector3 position)
    {   
        float minDist = Mathf.Infinity;
        Node minNode = null;
        foreach (Node node in _totalNodes)
        {
            Debug.Log(node.gameObject.name);
            var currentDist = Vector3.Distance(node.transform.position, position);

            if (currentDist < minDist)
            {
                minDist = currentDist;
                minNode = node;
            }
        }

        return minNode;
    }
}

