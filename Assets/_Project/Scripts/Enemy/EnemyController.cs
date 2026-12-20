using System.Collections.Generic;
using TanrininEli.Core.Events;
using TanrininEli.Core.FSM;
using TanrininEli.Core.Health;
using TanrininEli.Enemy.Data;
using TanrininEli.Enemy.States;
using UnityEngine;

namespace TanrininEli.Enemy
{
    /// <summary>
    /// Dusman FSM orkestratoru (Patrol, Chase, Attack, Dead).
    /// Olum aninda EventBus uzerinden EnemyKilledEvent yayinlar; Quest/Inventory modullerini dogrudan bilmez.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(HealthComponent), typeof(EnemySensor2D))]
    public sealed class EnemyController : MonoBehaviour, IEnemyContext, IDamageable
    {
        [Header("Veri ve Devriye")]
        [SerializeField] private EnemyConfigSO config;
        [SerializeField] private Transform[] patrolWaypoints;
        [SerializeField] private LayerMask attackTargetLayers;

        private readonly Collider2D[] _attackHitBuffer = new Collider2D[8];
        private ContactFilter2D _attackHitFilter;
        private Dictionary<EnemyStateType, EnemyStateBase> _states;
        private StateMachine _stateMachine;

        private Rigidbody2D _rb;
        private Collider2D _bodyCollider;
        private HealthComponent _health;
        private EnemySensor2D _sensor;
        private Vector2 _facingDirection = Vector2.down;
        private bool _deathSequenceExecuted;

        public EnemyConfigSO Config => config;
        public EnemyStateType CurrentStateType { get; private set; } = EnemyStateType.Patrol;
        public Vector2 Position => transform.position;
        public bool IsAlive => _health != null && _health.IsAlive;
        public float CurrentHealth => _health != null ? _health.CurrentHealth : 0f;
        public float MaxHealth => _health != null ? _health.MaxHealth : 0f;

        public bool HasTarget => _sensor != null && _sensor.HasTarget;
        public Vector2 TargetPosition => _sensor != null ? _sensor.TargetPosition : Position;
        public float DistanceToTarget => _sensor != null ? _sensor.DistanceToTarget : float.PositiveInfinity;
        public bool HasLineOfSightToTarget => _sensor != null && _sensor.HasLineOfSight;

        public int WaypointCount => patrolWaypoints != null ? patrolWaypoints.Length : 0;
        public int CurrentWaypointIndex { get; set; }
        public float AttackCooldownRemaining { get; set; }
        public IReadOnlyList<LootDropResult> LastRolledLoot { get; private set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _bodyCollider = GetComponent<Collider2D>();
            _health = GetComponent<HealthComponent>();
            _sensor = GetComponent<EnemySensor2D>();

            _rb.gravityScale = 0f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            _attackHitFilter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = attackTargetLayers,
                useTriggers = true
            };

            if (config != null)
            {
                _health.Initialize(config.MaxHealth);
            }

            BuildStateMachine();
        }

        private void OnEnable()
        {
            _health.Died += HandleDied;
        }

        private void OnDisable()
        {
            _health.Died -= HandleDied;
        }

        private void Start()
        {
            if (config == null)
            {
                Debug.LogError($"[EnemyController] '{name}' uzerinde EnemyConfigSO atanmamis!", this);
                enabled = false;
                return;
            }

            _stateMachine.Initialize(_states[EnemyStateType.Patrol]);
            CurrentStateType = EnemyStateType.Patrol;
        }

        private void Update()
        {
            if (config == null)
            {
                return;
            }

            if (AttackCooldownRemaining > 0f)
            {
                AttackCooldownRemaining = Mathf.Max(0f, AttackCooldownRemaining - Time.deltaTime);
            }

            if (IsAlive)
            {
                _sensor.Refresh(config.DetectionRadius, config.LoseTargetRadius);
            }

            _stateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            _stateMachine?.FixedTick(Time.fixedDeltaTime);
        }

        public void TakeDamage(in DamageInfo damage)
        {
            _health.TakeDamage(in damage);
        }

        public Vector2 GetWaypointPosition(int index)
        {
            if (patrolWaypoints == null || index < 0 || index >= patrolWaypoints.Length || patrolWaypoints[index] == null)
            {
                return Position;
            }

            return patrolWaypoints[index].position;
        }

        public void MoveTowards(Vector2 destination, float speed)
        {
            Vector2 delta = destination - Position;
            if (delta.sqrMagnitude < 0.0001f)
            {
                StopMovement();
                return;
            }

            Vector2 dir = delta.normalized;
            FaceDirection(dir);
            _rb.linearVelocity = dir * speed;
        }

        public void StopMovement()
        {
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
            }
        }

        public void FaceDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude > 0.0001f)
            {
                _facingDirection = direction.normalized;
            }
        }

        public void ExecuteAttackHit()
        {
            if (config == null || !IsAlive)
            {
                return;
            }

            Vector2 origin = Position + _facingDirection * (config.AttackRange * 0.6f);
            _attackHitFilter.SetLayerMask(attackTargetLayers);
            int hitCount = Physics2D.OverlapCircle(origin, config.AttackHitRadius, _attackHitFilter, _attackHitBuffer);

            var damage = new DamageInfo(config.AttackDamage, Position, gameObject, config.AttackKnockback);
            for (int i = 0; i < hitCount; i++)
            {
                Collider2D col = _attackHitBuffer[i];
                if (col == null || col.gameObject == gameObject)
                {
                    continue;
                }

                if (col.TryGetComponent(out IDamageable target) && target.IsAlive)
                {
                    target.TakeDamage(in damage);
                }
            }
        }

        public void OnDeathSequence()
        {
            if (_deathSequenceExecuted)
            {
                return;
            }

            _deathSequenceExecuted = true;
            StopMovement();

            if (_bodyCollider != null)
            {
                _bodyCollider.enabled = false;
            }

            string enemyId = config != null ? config.EnemyId : string.Empty;
            if (config != null && config.LootTable != null)
            {
                LastRolledLoot = config.LootTable.RollDrops();
            }

            EventBus.Global.Publish(new EnemyKilledEvent(GetEntityId(), enemyId, Position));
        }

        public void TransitionTo(EnemyStateType nextState)
        {
            if (_states == null || CurrentStateType == EnemyStateType.Dead)
            {
                return;
            }

            if (!_states.TryGetValue(nextState, out EnemyStateBase targetState))
            {
                return;
            }

            EnemyStateType previous = CurrentStateType;
            if (_stateMachine.ChangeState(targetState))
            {
                CurrentStateType = nextState;
                string enemyId = config != null ? config.EnemyId : string.Empty;
                EventBus.Global.Publish(new EnemyStateChangedEvent(
                    GetEntityId(),
                    enemyId,
                    previous.ToString(),
                    nextState.ToString()));
            }
        }

        private void BuildStateMachine()
        {
            _stateMachine = new StateMachine();
            _states = new Dictionary<EnemyStateType, EnemyStateBase>
            {
                { EnemyStateType.Patrol, new EnemyPatrolState(this) },
                { EnemyStateType.Chase, new EnemyChaseState(this) },
                { EnemyStateType.Attack, new EnemyAttackState(this) },
                { EnemyStateType.Dead, new EnemyDeadState(this) }
            };
        }

        private void HandleDied()
        {
            TransitionTo(EnemyStateType.Dead);
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
            {
                return;
            }

            Vector3 pos = transform.position;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(pos, config.DetectionRadius);

            Gizmos.color = new Color(1f, 0.55f, 0f, 0.8f);
            Gizmos.DrawWireSphere(pos, config.LoseTargetRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(pos, config.AttackRange);

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(pos, config.AttackExitRange);

            if (patrolWaypoints != null && patrolWaypoints.Length > 0)
            {
                Gizmos.color = Color.cyan;
                for (int i = 0; i < patrolWaypoints.Length; i++)
                {
                    if (patrolWaypoints[i] == null)
                    {
                        continue;
                    }

                    Gizmos.DrawWireSphere(patrolWaypoints[i].position, 0.25f);
                    Transform next = patrolWaypoints[(i + 1) % patrolWaypoints.Length];
                    if (next != null)
                    {
                        Gizmos.DrawLine(patrolWaypoints[i].position, next.position);
                    }
                }
            }
        }
    }
}
