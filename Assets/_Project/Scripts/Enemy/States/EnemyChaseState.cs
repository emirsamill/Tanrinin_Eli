namespace TanrininEli.Enemy.States
{
    /// <summary>
    /// FSM Durumu: Chase — Hedefi takip eder; menzile girince Attack'a, gozden kaybolunca Patrol'e gecer.
    /// </summary>
    public sealed class EnemyChaseState : EnemyStateBase
    {
        private float _lostSightTimer;

        public override EnemyStateType StateType => EnemyStateType.Chase;

        public EnemyChaseState(IEnemyContext context) : base(context)
        {
        }

        public override void OnEnter()
        {
            _lostSightTimer = 0f;
        }

        public override void OnTick(float deltaTime)
        {
            if (!Context.IsAlive)
            {
                Context.TransitionTo(EnemyStateType.Dead);
                return;
            }

            if (!Context.HasTarget)
            {
                Context.TransitionTo(EnemyStateType.Patrol);
                return;
            }

            bool targetVisibleInRange = Context.HasLineOfSightToTarget &&
                                        Context.DistanceToTarget <= Config.LoseTargetRadius;

            if (targetVisibleInRange)
            {
                _lostSightTimer = 0f;

                if (Context.DistanceToTarget <= Config.AttackRange)
                {
                    Context.TransitionTo(EnemyStateType.Attack);
                }

                return;
            }

            _lostSightTimer += deltaTime;
            if (_lostSightTimer >= Config.LoseTargetGraceTime)
            {
                Context.TransitionTo(EnemyStateType.Patrol);
            }
        }

        public override void OnFixedTick(float fixedDeltaTime)
        {
            if (!Context.IsAlive || !Context.HasTarget)
            {
                Context.StopMovement();
                return;
            }

            Context.MoveTowards(Context.TargetPosition, Config.ChaseSpeed);
        }

        public override void OnExit()
        {
            _lostSightTimer = 0f;
        }
    }
}
