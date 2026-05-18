using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    Node _start, _end;
    public NPC npc;
    public List<NPC> allNPCs = new List<NPC>();
    [SerializeField] LayerMask _mask;
    public Vector3 lastKnownPlayerPosition;
    public bool playerSpotted;
    public Transform player;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
      
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _end != null)
        {
            npc.SetPath(_end.transform.position);
        }
    }

    public void SetStartNode(Node start)
    {
        if (_start != null)
            _start.GetComponent<MeshRenderer>().material.color = Color.white;

        _start = start;

        _start.GetComponent<MeshRenderer>().material.color = Color.blue;
    }

    public void SetEndNode(Node end)
    {
        if (_end != null)
            _end.GetComponent<MeshRenderer>().material.color = Color.white;

        _end = end;

        _end.GetComponent<MeshRenderer>().material.color = Color.green;
    }

    public bool LineOfSight(Vector3 start, Vector3 end)
    {
        var dir = end - start;

        Debug.DrawRay(start, dir.normalized * dir.magnitude, Color.red);

        return !Physics.Raycast(start, dir, dir.magnitude, _mask);
    }
    public void AlertAllNPCs(Vector3 playerPosition)
    {
        lastKnownPlayerPosition = playerPosition;
        playerSpotted = true;

        foreach (NPC n in allNPCs)
        {
            if (n != null)
                n.SetPath(playerPosition);
        }
    }

}
