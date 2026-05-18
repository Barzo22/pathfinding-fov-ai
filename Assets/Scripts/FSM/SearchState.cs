using UnityEngine;

public class SearchState : IState
{
    NPC _npc;
    FSM _fsm;

    Vector3 _searchTarget;
    float _waitTime = 2.5f;  
    float _timer = 0f;
    bool _arrived = false;    

    public SearchState(NPC npc, FSM fsm)
    {
        _npc = npc;
        _fsm = fsm;
    }

    public void OnStart()
    {
        _searchTarget = GameManager.Instance.lastKnownPlayerPosition;
        _npc.SetPath(_searchTarget);
        _timer = 0f;
        _arrived = false;

        _waitTime += Random.Range(0.5f, 2f);
    }

    public void OnUpdate()
    {
        if (_npc.fov != null && _npc.fov.CanSeeTarget())
        {
            _fsm.ChangeState(State.Chase);
            return;
        }

        if (!_arrived && _npc.HasPath())
        {
            _npc.FollowPath();

            if (Vector3.Distance(_npc.transform.position, _searchTarget) <= 0.5f)
            {
                _arrived = true;
                _npc.ClearPath();
                _timer = 0f;
            }
        }
        else
        {
            _npc.transform.Rotate(Vector3.up * 60f * Time.deltaTime);

            _timer += Time.deltaTime;

            if (_timer >= _waitTime)
            {
                _fsm.ChangeState(State.Patrol);
            }
        }
    }

    public void OnExit()
    {
        _npc.ClearPath();
    }
}


