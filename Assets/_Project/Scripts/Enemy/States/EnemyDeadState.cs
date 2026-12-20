namespace TanrininEli.Enemy.States
{
    /// <summary>
    /// FSM Durumu: Dead — Geri donussuz (terminal) olum durumu.
    /// </summary>
    public sealed class EnemyDeadState : EnemyStateBase
    {
        public override EnemyStateType StateType => EnemyStateType.Dead;

        public EnemyDeadState(IEnemyContext context) : base(context)
        {
        }

        public override void OnEnter()
        {
            Context.StopMovement();
            Context.OnDeathSequence();
        }
    }
}
