namespace Infrastructure
{
    public interface IExitableState
    {
        void Exit();
    }

    public interface IState : IExitableState
    {
        void Enter();
    }

    public interface IPayloadState<TPayload> : IState
    {
        void Enter(TPayload payload);
    }
}