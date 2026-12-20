using UnityEngine;

namespace TanrininEli.Enemy.States
{
    /// <summary>
    /// FSM Durumu: Patrol — Devriye noktalari arasinda dolasir, hedef algilandiginda Chase'e gecer.
    /// </summary>
    public sealed class EnemyPatrolState : EnemyStateBase
    {
        private float _waitTimer;
        private bool _isWaiting;

        public override EnemyStateType StateType => EnemyStateType.Patrol;

        public EnemyPatrolState(IEnemyContext context) : base(context)
        {
        }

        public override void OnEnter()
        {
            _waitTimer = 0f;
            _isWaiting = false;
        }

        public override void OnTick(float deltaTime)
        {
            if (!Context.IsAlive)
            {
                Context.TransitionTo(EnemyStateType.Dead);
                return;
            }

            if (Context.HasTarget &&
                Context.DistanceToTarget <= Config.DetectionRadius &&
                Context.HasLineOfSightToTarget)
            {
                Context.TransitionTo(EnemyStateType.Chase);
                return;
            }

            if (Context.WaypointCount <= 0)
            {
                return;
            }

            if (_isWaiting)
            {
                _waitTimer += deltaTime;
                if (_waitTimer >= Config.WaypointWaitTime)
                {
                    _isWaiting = false;
                    _waitTimer = 0f;
                    Context.CurrentWaypointIndex = (Context.CurrentWaypointIndex + 1) % Context.WaypointCount;
                }

                return;
            }

            Vector2 waypoint = Context.GetWaypointPosition(Context.CurrentWaypointIndex);
            if (Vector2.Distance(Context.Position, waypoint) <= Config.WaypointTolerance)
            {
                _isWaiting = true;
                _waitTimer = 0f;
            }
        }

        public override void OnFixedTick(float fixedDeltaTime)
        {
            if (!Context.IsAlive || _isWaiting || Context.WaypointCount <= 0)
            {
                Context.StopMovement();
                return;
            }

            Vector2 waypoint = Context.GetWaypointPosition(Context.CurrentWaypointIndex);
            Context.MoveTowards(waypoint, Config.PatrolSpeed);
        }
    }
}
