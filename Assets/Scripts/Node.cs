using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    [SerializeField] List<Node> _neighbors = new List<Node>();
    public List<Node> Neighbors => _neighbors;

    public bool Block { get; private set; }
    public int Cost { get; private set; } = 1;

    private void Awake()
    {
        ManagerNodes.Subscribe(this);
    }

    private void OnDestroy()
    {
        ManagerNodes.Unsubscribe(this);
    }
    public void AddNeighbor(Node node)
    {
        if (!_neighbors.Contains(node))
            _neighbors.Add(node);
    }
    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(2))
        {
            Block = !Block;
            GetComponent<MeshRenderer>().material.color = Block ? Color.gray : Color.white;
        }
    } 
}
