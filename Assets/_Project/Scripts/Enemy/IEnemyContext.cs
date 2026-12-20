using TanrininEli.Enemy.Data;
using UnityEngine;

namespace TanrininEli.Enemy
{
    /// <summary>
    /// FSM durumlarinin MonoBehaviour'a dogrudan baglanmadan calismasini saglayan baglam arayuzu.
    /// </summary>
    public interface IEnemyContext
    {
        EnemyConfigSO Config { get; }
        Vector2 Position { get; }
        bool IsAlive { get; }

        bool HasTarget { get; }
        Vector2 TargetPosition { get; }
        float DistanceToTarget { get; }
        bool HasLineOfSightToTarget { get; }

        int WaypointCount { get; }
        int CurrentWaypointIndex { get; set; }
        Vector2 GetWaypointPosition(int index);

        float AttackCooldownRemaining { get; set; }

        void MoveTowards(Vector2 destination, float speed);
        void StopMovement();
        void FaceDirection(Vector2 direction);
        void ExecuteAttackHit();
        void OnDeathSequence();
        void TransitionTo(EnemyStateType nextState);
    }
}
