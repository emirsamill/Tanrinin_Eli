namespace TanrininEli.Enemy.States
{
    /// <summary>
    /// FSM Durumu: Attack — Windup (hazirlik) -> Strike (darbe) -> Recovery (toparlanma) dongusu.
    /// </summary>
    public sealed class EnemyAttackState : EnemyStateBase
    {
        private enum AttackPhase
        {
            Windup,
            Recovery
        }

        private AttackPhase _phase;
        private float _phaseTimer;

        public override EnemyStateType StateType => EnemyStateType.Attack;

        public EnemyAttackState(IEnemyContext context) : base(context)
        {
        }

        public override void OnEnter()
        {
            Context.StopMovement();

            if (Context.HasTarget)
            {
                Context.FaceDirection(Context.TargetPosition - Context.Position);
            }

            if (Context.AttackCooldownRemaining <= 0f)
            {
                BeginWindup();
            }
            else
            {
                _phase = AttackPhase.Recovery;
                _phaseTimer = 0f;
            }
        }

        public override void OnTick(float deltaTime)
        {
            if (!Context.IsAlive)
            {
                Context.TransitionTo(EnemyStateType.Dead);
                return;
            }

            if (_phase == AttackPhase.Windup)
            {
                _phaseTimer -= deltaTime;
                if (_phaseTimer <= 0f)
                {
                    Context.ExecuteAttackHit();
                    Context.AttackCooldownRemaining = Config.AttackCooldown;
                    _phase = AttackPhase.Recovery;
                    _phaseTimer = Config.AttackRecoveryDuration;
                }

                return;
            }

            _phaseTimer -= deltaTime;
            if (_phaseTimer > 0f)
            {
                return;
            }

            if (!Context.HasTarget || Context.DistanceToTarget > Config.LoseTargetRadius)
            {
                Context.TransitionTo(EnemyStateType.Patrol);
                return;
            }

            if (Context.DistanceToTarget > Config.AttackExitRange || !Context.HasLineOfSightToTarget)
            {
                Context.TransitionTo(EnemyStateType.Chase);
                return;
            }

            if (Context.AttackCooldownRemaining <= 0f)
            {
                Context.FaceDirection(Context.TargetPosition - Context.Position);
                BeginWindup();
            }
        }

        public override void OnFixedTick(float fixedDeltaTime)
        {
            Context.StopMovement();
        }

        private void BeginWindup()
        {
            _phase = AttackPhase.Windup;
            _phaseTimer = Config.AttackWindupDuration;
        }
    }
}
