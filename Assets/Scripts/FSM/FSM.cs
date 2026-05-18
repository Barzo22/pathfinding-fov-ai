using System.Collections.Generic;

public enum State
{
    Patrol,
    Chase,
    Search,
    ReturnToPatrol,
}

public class FSM
{
    Dictionary<State, IState> _allStates = new Dictionary<State, IState>();
    IState _currentState;

    public void AddState(State name, IState newState)
    {
        if (_allStates.ContainsKey(name)) return;
        _allStates.Add(name, newState);
    }

    public void ChangeState(State name)
    {
        if (_currentState != null)
            _currentState.OnExit();

        _currentState = _allStates[name];
        _currentState.OnStart();
    }

    public void OnUpdateState()
    {
        if (_currentState != null) _currentState.OnUpdate();
    }
}

