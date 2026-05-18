using UnityEngine;
public class ChaseState : IState
{
    NPC _npc;
    Transform _player;
    FSM _fsm;

    float _repathTimer = 0f;
    const float _repathInterval = 0.75f;
    Vector3 _lastTargetPos;

    public ChaseState(NPC npc, Transform player, FSM fsm)
    {
        _npc = npc;
        _player = player;
        _fsm = fsm;
    }

    public void OnStart()
    {
        _npc.SetPath(_player.position);
        _lastTargetPos = _player.position;
        _repathTimer = 0f;
    }

    public void OnUpdate()
    {
        _repathTimer += Time.deltaTime;

        if (_npc.fov != null && !_npc.fov.CanSeeTarget())
        {
            GameManager.Instance.lastKnownPlayerPosition = _player.position;
            _fsm.ChangeState(State.Search);
            return;
        }


        if (Vector3.Distance(_lastTargetPos, _player.position) > 1f || _repathTimer >= _repathInterval)
        {
            _npc.SetPath(_player.position);
            _lastTargetPos = _player.position;
            _repathTimer = 0f;
        }

        _npc.FollowPath();
    }

    public void OnExit()
    {
        _npc.ClearPath();
    }
}

