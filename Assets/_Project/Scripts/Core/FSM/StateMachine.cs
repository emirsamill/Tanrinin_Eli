using System;

namespace TanrininEli.Core.FSM
{
    /// <summary>
    /// Generic ve test edilebilir Sonlu Durum Makinesi (FSM) motoru.
    /// </summary>
    public sealed class StateMachine
    {
        public IState CurrentState { get; private set; }

        public event Action<IState, IState> StateChanged;

        public void Initialize(IState initialState)
        {
            if (initialState == null)
            {
                throw new ArgumentNullException(nameof(initialState));
            }

            CurrentState = initialState;
            StateChanged?.Invoke(null, CurrentState);
            CurrentState.OnEnter();
        }

        public bool ChangeState(IState nextState)
        {
            if (nextState == null || ReferenceEquals(CurrentState, nextState))
            {
                return false;
            }

            IState previousState = CurrentState;
            previousState?.OnExit();

            CurrentState = nextState;
            StateChanged?.Invoke(previousState, CurrentState);
            CurrentState.OnEnter();

            return true;
        }

        public void Tick(float deltaTime)
        {
            CurrentState?.OnTick(deltaTime);
        }

        public void FixedTick(float fixedDeltaTime)
        {
            CurrentState?.OnFixedTick(fixedDeltaTime);
        }
    }
}
