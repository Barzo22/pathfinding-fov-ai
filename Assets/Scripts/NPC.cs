using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] float _maxSpeed = 5f;                
    [SerializeField] float _steeringStrength = 3f;        
    [SerializeField] float _rotationSpeed = 10f;          
    [SerializeField] public Transform[] _waypointsPatrol;        

    private List<Node> _path = new List<Node>();
    private int _indexPatrol;
    private Vector3 _velocity = Vector3.zero;
    private FSM _fsm;
    public int PathCount() => _path?.Count ?? 0;
    public CharacterFOV fov; 
    void Start()
    {
        if (fov == null) fov = GetComponent<CharacterFOV>();
        if (fov != null) fov.ownerNPC = this;

        GameManager.Instance.allNPCs.Add(this);
        _fsm = new FSM();

        _fsm.AddState(State.Patrol, new PatrolState(this, _fsm));
        _fsm.AddState(State.Chase, new ChaseState(this, GameManager.Instance.player.transform, _fsm));
        _fsm.AddState(State.Search, new SearchState(this, _fsm));

        _fsm.ChangeState(State.Patrol);
    }
    void Update()
    {
        _fsm.OnUpdateState();
    }
    public void SetPath(Vector3 positionEnd)
    {
        Node start = ManagerNodes.GetNode(transform.position);
        Node end = ManagerNodes.GetNode(positionEnd);

        if (start == null || end == null)
        {
            Debug.LogWarning($"{name}: Nodo de inicio o fin es NULL");
            return;
        }

        var path = Pathfinding.CalculateAStar(start, end);

        if (path == null)
        {
            Debug.LogWarning($"{name}: Path resultó NULL");
            return;
        }

        _path = new List<Node>(path);
        Debug.Log($"{name}: Path calculado con {_path.Count} nodos");
    }


    public void FollowPath()
    {
        if (_path.Count == 0) return;

        Vector3 current = _path[0].transform.position;
        Vector3 next = _path[Mathf.Min(1, _path.Count - 1)].transform.position;
        Vector3 target = Vector3.Lerp(current, next, 0.5f); 
        MoveWithSteering(target);

        if (Vector3.Distance(transform.position, target) <= 0.3f)
            _path.RemoveAt(0);
    }
    public void MoveWithSteering(Vector3 target)
    {
        target.y = transform.position.y;

        Vector3 toTarget = target - transform.position;
        float distance = toTarget.magnitude;

        float slowRadius = 1.0f; 
        float targetSpeed = _maxSpeed;

        if (distance < slowRadius)
            targetSpeed = Mathf.Lerp(0, _maxSpeed, distance / slowRadius);

        Vector3 desired = toTarget.normalized * targetSpeed;
        Vector3 steering = desired - _velocity;
        steering = Vector3.ClampMagnitude(steering, _steeringStrength);

        _velocity = Vector3.ClampMagnitude(_velocity + steering * Time.deltaTime, _maxSpeed);
        transform.position += _velocity * Time.deltaTime;

        if (_velocity.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(_velocity.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, _rotationSpeed * Time.deltaTime);
        }
    }
    public Vector3 LastDestination()
    {
        if (_path == null || _path.Count == 0)
            return transform.position;
        return _path[_path.Count - 1].transform.position;
    }
    public bool HasPath()
    {
        return _path != null && _path.Count > 0;
    }

    public void ClearPath()
    {
        _path.Clear();
    }

}


