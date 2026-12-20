using System.Collections.Generic;
using NUnit.Framework;
using TanrininEli.Core.FSM;
using TanrininEli.Enemy;
using TanrininEli.Enemy.Data;
using TanrininEli.Enemy.States;
using UnityEngine;

namespace TanrininEli.Tests.EditMode
{
    public sealed class EnemyFsmTests
    {
        private EnemyConfigSO _config;
        private FakeEnemyContext _context;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<EnemyConfigSO>();
            _config.ConfigureForTest(
                id: "enemy_steppe_wolf",
                hp: 50f,
                detectRadius: 6f,
                loseRadius: 10f,
                graceTime: 2f,
                atkRange: 1.5f,
                atkExitRange: 2.2f,
                windup: 0.3f,
                recovery: 0.4f,
                cooldown: 1.0f,
                waitTime: 1.0f);

            _context = new FakeEnemyContext(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Patrol_CyclesWaypointsAfterWaitTime()
        {
            _context.Waypoints.Add(Vector2.zero);
            _context.Waypoints.Add(new Vector2(5f, 0f));
            _context.Position = Vector2.zero;

            _context.Tick(0.1f); // reaches waypoint 0, enters wait
            Assert.AreEqual(0, _context.CurrentWaypointIndex);

            _context.Tick(1.05f); // exceeds wait time -> advances to waypoint 1
            Assert.AreEqual(1, _context.CurrentWaypointIndex);
            Assert.AreEqual(EnemyStateType.Patrol, _context.CurrentState);
        }

        [Test]
        public void Patrol_ToChase_RequiresDetectionRadiusAndLineOfSight()
        {
            _context.HasTarget = true;
            _context.TargetPosition = new Vector2(5f, 0f);
            _context.HasLineOfSightToTarget = false;

            _context.Tick(0.1f);
            Assert.AreEqual(EnemyStateType.Patrol, _context.CurrentState);

            _context.HasLineOfSightToTarget = true;
            _context.Tick(0.1f);
            Assert.AreEqual(EnemyStateType.Chase, _context.CurrentState);
        }

        [Test]
        public void Chase_ToAttack_ExecutesHitOnceAfterWindup_ThenExitsToChase()
        {
            _context.HasTarget = true;
            _context.HasLineOfSightToTarget = true;
            _context.TargetPosition = new Vector2(4f, 0f);
            _context.Tick(0.1f); // Patrol -> Chase
            Assert.AreEqual(EnemyStateType.Chase, _context.CurrentState);

            _context.TargetPosition = new Vector2(1.2f, 0f);
            _context.Tick(0.1f); // Chase -> Attack
            Assert.AreEqual(EnemyStateType.Attack, _context.CurrentState);
            Assert.AreEqual(0, _context.AttackHitCount);

            _context.Tick(0.2f); // still in Windup (0.3s)
            Assert.AreEqual(0, _context.AttackHitCount);

            _context.Tick(0.15f); // Windup finishes -> Strike executes once
            Assert.AreEqual(1, _context.AttackHitCount);
            Assert.Greater(_context.AttackCooldownRemaining, 0f);

            // Target moves outside AttackExitRange (2.2) but inside LoseTargetRadius (10)
            _context.TargetPosition = new Vector2(3.5f, 0f);
            _context.Tick(0.45f); // Recovery (0.4s) completes -> Chase
            Assert.AreEqual(EnemyStateType.Chase, _context.CurrentState);
        }

        [Test]
        public void Chase_ReturnsToPatrol_AfterLoseTargetGraceTime()
        {
            _context.HasTarget = true;
            _context.HasLineOfSightToTarget = true;
            _context.TargetPosition = new Vector2(4f, 0f);
            _context.Tick(0.1f);
            Assert.AreEqual(EnemyStateType.Chase, _context.CurrentState);

            _context.TargetPosition = new Vector2(15f, 0f); // beyond LoseTargetRadius (10)
            _context.Tick(1.0f);
            Assert.AreEqual(EnemyStateType.Chase, _context.CurrentState);

            _context.Tick(1.1f); // exceeds LoseTargetGraceTime (2.0)
            Assert.AreEqual(EnemyStateType.Patrol, _context.CurrentState);
        }

        [Test]
        public void AnyState_TransitionsToDeadImmediately_AndCannotLeaveDead()
        {
            _context.HasTarget = true;
            _context.HasLineOfSightToTarget = true;
            _context.TargetPosition = new Vector2(1.0f, 0f);
            _context.Tick(0.1f); // Patrol -> Chase
            _context.Tick(0.1f); // Chase -> Attack (mid-Windup)
            Assert.AreEqual(EnemyStateType.Attack, _context.CurrentState);

            _context.IsAlive = false;
            _context.Tick(0.1f); // interrupts Windup -> Dead without landing hit

            Assert.AreEqual(EnemyStateType.Dead, _context.CurrentState);
            Assert.AreEqual(0, _context.AttackHitCount);
            Assert.AreEqual(1, _context.DeathSequenceCount);

            // Terminal state lock check
            _context.TransitionTo(EnemyStateType.Patrol);
            Assert.AreEqual(EnemyStateType.Dead, _context.CurrentState);
            Assert.AreEqual(1, _context.DeathSequenceCount);
        }

        private sealed class FakeEnemyContext : IEnemyContext
        {
            private readonly StateMachine _fsm = new StateMachine();
            private readonly Dictionary<EnemyStateType, EnemyStateBase> _states;

            public EnemyConfigSO Config { get; }
            public Vector2 Position { get; set; }
            public bool IsAlive { get; set; } = true;
            public bool HasTarget { get; set; }
            public Vector2 TargetPosition { get; set; }
            public float DistanceToTarget => HasTarget ? Vector2.Distance(Position, TargetPosition) : float.PositiveInfinity;
            public bool HasLineOfSightToTarget { get; set; }
            public List<Vector2> Waypoints { get; } = new List<Vector2>();
            public int WaypointCount => Waypoints.Count;
            public int CurrentWaypointIndex { get; set; }
            public float AttackCooldownRemaining { get; set; }

            public EnemyStateType CurrentState { get; private set; } = EnemyStateType.Patrol;
            public int AttackHitCount { get; private set; }
            public int DeathSequenceCount { get; private set; }

            public FakeEnemyContext(EnemyConfigSO config)
            {
                Config = config;
                _states = new Dictionary<EnemyStateType, EnemyStateBase>
                {
                    { EnemyStateType.Patrol, new EnemyPatrolState(this) },
                    { EnemyStateType.Chase, new EnemyChaseState(this) },
                    { EnemyStateType.Attack, new EnemyAttackState(this) },
                    { EnemyStateType.Dead, new EnemyDeadState(this) }
                };

                _fsm.Initialize(_states[EnemyStateType.Patrol]);
            }

            public void Tick(float deltaTime)
            {
                if (AttackCooldownRemaining > 0f)
                {
                    AttackCooldownRemaining = Mathf.Max(0f, AttackCooldownRemaining - deltaTime);
                }

                _fsm.Tick(deltaTime);
            }

            public Vector2 GetWaypointPosition(int index) => Waypoints[index];
            public void MoveTowards(Vector2 destination, float speed) { }
            public void StopMovement() { }
            public void FaceDirection(Vector2 direction) { }
            public void ExecuteAttackHit() => AttackHitCount++;
            public void OnDeathSequence() => DeathSequenceCount++;

            public void TransitionTo(EnemyStateType nextState)
            {
                if (CurrentState == EnemyStateType.Dead)
                {
                    return;
                }

                if (_fsm.ChangeState(_states[nextState]))
                {
                    CurrentState = nextState;
                }
            }
        }
    }
}
