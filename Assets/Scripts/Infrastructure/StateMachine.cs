using System;
using System.Collections.Generic;

namespace Infrastructure
{
    public class StateMachine
    {
        private readonly Dictionary<Type, IExitableState> _states;
        private IExitableState _currentState;

        public StateMachine(GameBootstrapper bootstrapper, UIEventsService uiEventsService, SceneLoader sceneLoader)
        {
            _states = new Dictionary<Type, IExitableState>()
            {
                 [typeof(MainMenuState)] = new MainMenuState(),
                 [typeof(GameLoadState)] = new GameLoadState(bootstrapper, this, uiEventsService, sceneLoader),
                 [typeof(GarageMenuState)] = new GarageMenuState(bootstrapper, this, uiEventsService),
                 [typeof(StylingCategoriesState)] = new StylingCategoriesState(bootstrapper, this, uiEventsService),
                 [typeof(SetColorState)] = new SetColorState(bootstrapper, uiEventsService, this),
                 
            };
        }

        public void Enter<TState>() where TState : class, IState
        {
            TState newState = ChangeState<TState>();
            newState.Enter();
        }

        private TState ChangeState<TState>() where TState : class, IExitableState
        {
            _currentState?.Exit();
            TState state = GetState<TState>();
            _currentState = state;
            return state;
        }

        public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadState<TPayload>
        {
            TState state = GetState<TState>();
            state.Enter(payload);
        }

        private TState GetState<TState>() where TState : class, IExitableState => _states[typeof(TState)] as TState;
    }
}