namespace CardCore.Architecture.StateMachine
{
    public interface IState
    {
        void Enter();
        void Update();
        void Exit();
    }
}
