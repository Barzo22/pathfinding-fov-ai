using UnityEngine;
public class PatrolState : IState
{
    NPC _npc;
    FSM _fsm;
    int _indexPatrol;

    public PatrolState(NPC npc, FSM fsm)
    {
        _npc = npc;
        _fsm = fsm;
        _indexPatrol = 0;
    }

    public void OnStart()
    {
        if (_npc._waypointsPatrol.Length > 0)
            _npc.SetPath(_npc._waypointsPatrol[_indexPatrol].position);
    }

    public void OnUpdate()
    {
        if (_npc._waypointsPatrol.Length == 0) return;

        _npc.FollowPath();

        if (!_npc.HasPath())
        {
            _indexPatrol = (_indexPatrol + 1) % _npc._waypointsPatrol.Length;
            _npc.SetPath(_npc._waypointsPatrol[_indexPatrol].position);
        }

        if (_npc.fov != null && _npc.fov.CanSeeTarget())
        {
            GameManager.Instance.AlertAllNPCs(_npc.fov.target.position);
            _fsm.ChangeState(State.Chase);
        }

    }

    public void OnExit()
    {
        _npc.ClearPath();
    }
}

