using UnityEngine;

namespace CardCore.Architecture.StateMachine
{
    public class GameStateMachine : MonoBehaviour
    {
        private IState _currentState;

        public void ChangeState(IState newState)
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        void Update()
        {
            _currentState?.Update();
        }
    }
}
