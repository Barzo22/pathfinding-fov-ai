using System.Collections.Generic;
using UnityEngine;

public class PathfindingTester : MonoBehaviour
{
    public Node startNode;
    public Node goalNode;

    private List<Node> path = new List<Node>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            path = Pathfinding.CalculateAStar(startNode, goalNode);

            foreach (Node n in ManagerNodes.AllNodes)
                n.GetComponent<MeshRenderer>().material.color = Color.white;

            foreach (Node n in path)
                n.GetComponent<MeshRenderer>().material.color = Color.green;

            startNode.GetComponent<MeshRenderer>().material.color = Color.blue;
            goalNode.GetComponent<MeshRenderer>().material.color = Color.red;
        }

    }
    void OnDrawGizmos()
    {
        if (path == null || path.Count < 2) return;

        Gizmos.color = Color.green;
        for (int i = 0; i < path.Count - 1; i++)
        {
            Gizmos.DrawLine(path[i].transform.position, path[i + 1].transform.position);
            Gizmos.DrawSphere(path[i].transform.position, 0.2f);
        }

        if (startNode != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(startNode.transform.position, 0.25f);
        }

        if (goalNode != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(goalNode.transform.position, 0.25f);
        }
    }

}
