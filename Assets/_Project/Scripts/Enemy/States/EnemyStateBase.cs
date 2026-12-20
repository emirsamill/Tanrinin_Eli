using TanrininEli.Core.FSM;
using TanrininEli.Enemy.Data;

namespace TanrininEli.Enemy.States
{
    public abstract class EnemyStateBase : IState
    {
        protected readonly IEnemyContext Context;
        protected EnemyConfigSO Config => Context.Config;

        public abstract EnemyStateType StateType { get; }
        public string Name => StateType.ToString();

        protected EnemyStateBase(IEnemyContext context)
        {
            Context = context;
        }

        public virtual void OnEnter() { }
        public virtual void OnTick(float deltaTime) { }
        public virtual void OnFixedTick(float fixedDeltaTime) { }
        public virtual void OnExit() { }
    }
}
