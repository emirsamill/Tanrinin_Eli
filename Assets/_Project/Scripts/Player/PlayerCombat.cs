using TanrininEli.Core.Events;
using TanrininEli.Core.Events.Channels;
using TanrininEli.Core.Health;
using TanrininEli.Player.Data;
using UnityEngine;

namespace TanrininEli.Player
{
    /// <summary>
    /// Oyuncunun yakin dovus saldiri kontrolcusu ve can olaylari koprusu.
    /// IDamageable arayuzu sayesinde Enemy sinifina dogrudan bagimlilik kurmaz.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerMotor2D motor;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private LayerMask enemyLayers;

        [Header("Opsiyonel ScriptableObject Event Kanallari (UI/Audio)")]
        [SerializeField] private VoidEventChannelSO onPlayerDiedChannel;

        private readonly Collider2D[] _hitBuffer = new Collider2D[16];
        private ContactFilter2D _hitFilter;
        private HealthComponent _health;
        private float _cooldownRemaining;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            if (motor == null)
            {
                motor = GetComponent<PlayerMotor2D>();
            }

            if (inputReader == null)
            {
                inputReader = GetComponent<PlayerInputReader>();
            }

            _hitFilter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = enemyLayers,
                useTriggers = true
            };

            if (stats != null)
            {
                _health.Initialize(stats.MaxHealth);
            }
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.AttackPressed += TryAttack;
            }

            _health.Damaged += HandleDamaged;
            _health.Died += HandleDied;
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.AttackPressed -= TryAttack;
            }

            _health.Damaged -= HandleDamaged;
            _health.Died -= HandleDied;
        }

        private void Update()
        {
            if (_cooldownRemaining > 0f)
            {
                _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
            }
        }

        public void TryAttack()
        {
            if (!_health.IsAlive || _cooldownRemaining > 0f)
            {
                return;
            }

            float damageAmount = stats != null ? stats.AttackDamage : 20f;
            float range = stats != null ? stats.AttackRange : 1.6f;
            float radius = stats != null ? stats.AttackRadius : 0.85f;
            float cooldown = stats != null ? stats.AttackCooldown : 0.45f;
            float knockback = stats != null ? stats.KnockbackForce : 4.0f;

            Vector2 facing = motor != null ? motor.FacingDirection : Vector2.down;
            Vector2 attackOrigin = (Vector2)transform.position + facing * (range * 0.65f);

            _hitFilter.SetLayerMask(enemyLayers);
            int hitCount = Physics2D.OverlapCircle(attackOrigin, radius, _hitFilter, _hitBuffer);

            var damage = new DamageInfo(damageAmount, transform.position, gameObject, knockback);
            for (int i = 0; i < hitCount; i++)
            {
                Collider2D col = _hitBuffer[i];
                if (col == null || col.gameObject == gameObject)
                {
                    continue;
                }

                if (col.TryGetComponent(out IDamageable damageable) && damageable.IsAlive)
                {
                    damageable.TakeDamage(in damage);
                }
            }

            _cooldownRemaining = cooldown;
        }

        private void HandleDamaged(DamageInfo info)
        {
            EventBus.Global.Publish(new PlayerDamagedEvent(info.Amount, _health.CurrentHealth, _health.MaxHealth));
        }

        private void HandleDied()
        {
            if (motor != null)
            {
                motor.SetMovementLocked(true);
            }

            EventBus.Global.Publish(new PlayerDiedEvent(transform.position));
            onPlayerDiedChannel?.Raise();
        }

        private void OnDrawGizmosSelected()
        {
            float range = stats != null ? stats.AttackRange : 1.6f;
            float radius = stats != null ? stats.AttackRadius : 0.85f;
            Vector2 facing = motor != null ? motor.FacingDirection : Vector2.down;
            Vector2 attackOrigin = (Vector2)transform.position + facing * (range * 0.65f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(attackOrigin, radius);
        }
    }
}
